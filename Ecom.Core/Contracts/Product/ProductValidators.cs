using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Contracts.Product
{
    public class ProductRequestValidator : AbstractValidator<ProductRequest>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
        private const long MaxFileSize = 5 * 1024 * 1024;

        public ProductRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.OldPrice).GreaterThan(x => x.Price).When(x => x.OldPrice.HasValue)
                .WithMessage("Old price must be greater than the price.");
            RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CategoryId).GreaterThan(0);

            RuleFor(x => x.Photos)
                .Must(p => p!.Count <= 6).WithMessage("Maximum 6 photos per request.")
                .When(x => x.Photos is not null);

            RuleForEach(x => x.Photos)
                .Must(BeValidImage).WithMessage("Photos must be images (jpg, png, gif, webp) under 5MB.");
        }

        private static bool BeValidImage(IFormFile file) =>
            file.Length > 0 &&
            file.Length <= MaxFileSize &&
            AllowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant());
    }

    public class ProductQueryValidator : AbstractValidator<ProductQuery>
    {
        public ProductQueryValidator()
        {
            RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue);
            RuleFor(x => x.MaxPrice).GreaterThanOrEqualTo(x => x.MinPrice ?? 0).When(x => x.MaxPrice.HasValue);
            RuleFor(x => x.Sort).Must(s => ProductSort.All.Contains(s!.ToLower()))
                .When(x => !string.IsNullOrEmpty(x.Sort))
                .WithMessage($"Sort must be one of: {string.Join(", ", ProductSort.All)}");
        }
    }
}
