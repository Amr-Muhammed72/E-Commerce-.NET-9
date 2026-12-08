using FluentValidation;

namespace Ecom.Core.Contracts.Review
{
    public record ReviewRequest(int Rating, string? Comment);

    public record ReviewResponse(int Id, int Rating, string? Comment, string UserId, string UserName, DateTime CreatedAt);

    public class ReviewRequestValidator : AbstractValidator<ReviewRequest>
    {
        public ReviewRequestValidator()
        {
            RuleFor(x => x.Rating).InclusiveBetween(1, 5);
            RuleFor(x => x.Comment).MaximumLength(1000);
        }
    }
}
