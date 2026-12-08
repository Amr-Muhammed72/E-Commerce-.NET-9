using FluentValidation;

namespace Ecom.Core.Contracts.Category
{
    public record CategoryRequest(string Name, string Description);

    public record CategoryResponse(int Id, string Name, string Description, int ProductsCount);

    public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
    {
        public CategoryRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        }
    }
}
