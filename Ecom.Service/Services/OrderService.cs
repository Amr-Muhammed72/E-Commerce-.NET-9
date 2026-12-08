using Ecom.Core.Common;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Entities.Orders;
using Ecom.Core.Errors;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Core.Interfaces.Services;
using Ecom.Core.Interfaces.Providers;
using Ecom.Service.Helpers;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Ecom.Service.Services
{
    public class OrderService : IOrderService
    {
        private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
        {
            [OrderStatus.Pending] = [OrderStatus.Processing, OrderStatus.Cancelled],
            [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
            [OrderStatus.Shipped] = [OrderStatus.Delivered],
            [OrderStatus.Delivered] = [],
            [OrderStatus.Cancelled] = []
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPaymentService _paymentService;
        private readonly IEmailService _emailService;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IPaymentService paymentService,
            IEmailService emailService,
            ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _paymentService = paymentService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<Result<OrderResponse>> CreateAsync(string userId, CreateOrderRequest request)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            if (cart is null || cart.Items.Count == 0)
                return CartErrors.Empty;

            var address = await _unitOfWork.Addresses.FirstOrDefaultAsync(a => a.Id == request.AddressId && a.UserId == userId);
            if (address is null)
                return AddressErrors.NotFound;

            var deliveryMethod = await _unitOfWork.DeliveryMethods.GetByIdAsync(request.DeliveryMethodId);
            if (deliveryMethod is null)
                return DeliveryMethodErrors.NotFound;

            foreach (var item in cart.Items)
            {
                if (!item.Product.IsActive)
                    return new Error(ProductErrors.Unavailable.Code, $"'{item.Product.Name}' is no longer available.", StatusCodes.Status400BadRequest);

                if (item.Quantity > item.Product.Stock)
                    return new Error(CartErrors.OutOfStock.Code, $"Only {item.Product.Stock} left of '{item.Product.Name}'.", StatusCodes.Status400BadRequest);
            }

            var subtotal = cart.Items.Sum(i => i.Product.Price * i.Quantity);
            var discount = 0m;
            string? couponCode = null;

            if (!string.IsNullOrWhiteSpace(request.CouponCode))
            {
                var coupon = await CouponService.ValidateAsync(_unitOfWork, request.CouponCode, subtotal);
                if (coupon.IsFailure)
                    return coupon.Error;

                discount = coupon.Value.CalculateDiscount(subtotal);
                couponCode = coupon.Value.Code;
                coupon.Value.TimesUsed++;
            }

            var user = await _userManager.FindByIdAsync(userId);

            var order = new Order
            {
                UserId = userId,
                BuyerEmail = user!.Email!,
                PaymentMethod = request.PaymentMethod,
                ShippingAddress = address.Adapt<ShippingAddress>(),
                DeliveryMethodId = deliveryMethod.Id,
                CouponCode = couponCode,
                Subtotal = subtotal,
                Discount = discount,
                ShippingCost = deliveryMethod.Price,
                Total = subtotal - discount + deliveryMethod.Price,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    PictureUrl = i.Product.Photos.Select(p => p.ImageName).FirstOrDefault(),
                    UnitPrice = i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            foreach (var item in cart.Items)
                item.Product.Stock -= item.Quantity;

            cart.Items.Clear();
            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            await NotifyAsync(order.BuyerEmail, $"Order #{order.Id} confirmed", EmailTemplates.OrderPlaced(order.Id, order.Total));

            return await GetUserOrderAsync(userId, order.Id);
        }

        public async Task<PagedResponse<OrderSummaryResponse>> GetUserOrdersAsync(string userId, OrderQuery query)
        {
            var (items, total) = await _unitOfWork.Orders.GetPagedAsync(query, userId);
            return PagedResponse<OrderSummaryResponse>.Create(items.Adapt<List<OrderSummaryResponse>>(), total, query);
        }

        public async Task<Result<OrderResponse>> GetUserOrderAsync(string userId, int id)
        {
            var order = await _unitOfWork.Orders.GetDetailsAsync(id, userId);
            return order is null ? OrderErrors.NotFound : Result.Success(order.Adapt<OrderResponse>());
        }

        public async Task<Result> CancelAsync(string userId, int id)
        {
            var order = await _unitOfWork.Orders.GetDetailsAsync(id, userId);
            if (order is null)
                return Result.Failure(OrderErrors.NotFound);

            if (!order.CanBeCancelled)
                return Result.Failure(OrderErrors.CannotCancel);

            await CancelOrderAsync(order);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result<OrderResponse>> PayAsync(string userId, int id, PayOrderRequest request)
        {
            var order = await _unitOfWork.Orders.GetDetailsAsync(id, userId);
            if (order is null)
                return OrderErrors.NotFound;

            if (order.PaymentMethod != PaymentMethod.Card)
                return OrderErrors.NotCardPayment;

            if (order.PaymentStatus == PaymentStatus.Paid)
                return OrderErrors.AlreadyPaid;

            if (order.Status == OrderStatus.Cancelled)
                return OrderErrors.InvalidStatus;

            var payment = await _paymentService.ChargeAsync(order.Total, request.CardNumber, request.Cvv);
            if (!payment.Succeeded)
            {
                order.PaymentStatus = PaymentStatus.Failed;
                await _unitOfWork.CompleteAsync();
                return OrderErrors.PaymentFailed;
            }

            order.PaymentStatus = PaymentStatus.Paid;
            order.PaymentReference = payment.Reference;
            order.Status = OrderStatus.Processing;
            order.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.CompleteAsync();

            return Result.Success(order.Adapt<OrderResponse>());
        }

        public async Task<PagedResponse<OrderSummaryResponse>> GetAllAsync(OrderQuery query)
        {
            var (items, total) = await _unitOfWork.Orders.GetPagedAsync(query);
            return PagedResponse<OrderSummaryResponse>.Create(items.Adapt<List<OrderSummaryResponse>>(), total, query);
        }

        public async Task<Result<OrderResponse>> GetAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetDetailsAsync(id);
            return order is null ? OrderErrors.NotFound : Result.Success(order.Adapt<OrderResponse>());
        }

        public async Task<Result> UpdateStatusAsync(int id, UpdateOrderStatusRequest request)
        {
            var order = await _unitOfWork.Orders.GetDetailsAsync(id);
            if (order is null)
                return Result.Failure(OrderErrors.NotFound);

            if (!AllowedTransitions[order.Status].Contains(request.Status))
                return Result.Failure(new Error(OrderErrors.InvalidStatus.Code,
                    $"Cannot change order status from {order.Status} to {request.Status}.", StatusCodes.Status400BadRequest));

            if (order.PaymentMethod == PaymentMethod.Card && order.PaymentStatus != PaymentStatus.Paid && request.Status != OrderStatus.Cancelled)
                return Result.Failure(new Error(OrderErrors.InvalidStatus.Code, "Card order is not paid yet.", StatusCodes.Status400BadRequest));

            if (request.Status == OrderStatus.Cancelled)
            {
                await CancelOrderAsync(order);
            }
            else
            {
                order.Status = request.Status;
                order.UpdatedAt = DateTime.UtcNow;

                if (request.Status == OrderStatus.Delivered && order.PaymentMethod == PaymentMethod.CashOnDelivery)
                    order.PaymentStatus = PaymentStatus.Paid;
            }

            await _unitOfWork.CompleteAsync();
            await NotifyAsync(order.BuyerEmail, $"Order #{order.Id} update", EmailTemplates.OrderStatusChanged(order.Id, order.Status.ToString()));

            return Result.Success();
        }

        private async Task CancelOrderAsync(Order order)
        {
            var products = await _unitOfWork.Products.GetByIdsAsync(order.Items.Select(i => i.ProductId));
            foreach (var item in order.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product is not null)
                    product.Stock += item.Quantity;
            }

            if (order.CouponCode is not null)
            {
                var coupon = await _unitOfWork.Coupons.FirstOrDefaultAsync(c => c.Code == order.CouponCode);
                if (coupon is { TimesUsed: > 0 })
                    coupon.TimesUsed--;
            }

            if (order.PaymentStatus == PaymentStatus.Paid)
                order.PaymentStatus = PaymentStatus.Refunded;

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;
        }

        private async Task NotifyAsync(string to, string subject, string body)
        {
            try
            {
                await _emailService.SendAsync(to, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order email to {Email}", to);
            }
        }
    }
}
