using FluentValidation;

namespace Inventory.API.Application.Products.UpdateProductDetails
{
    public class UpdateProductDetailsCommandValidator : AbstractValidator<UpdateProductDetailsCommand>
    {
        public UpdateProductDetailsCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}
