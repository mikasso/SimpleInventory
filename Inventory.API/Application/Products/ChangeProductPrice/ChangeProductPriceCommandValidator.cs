using FluentValidation;

namespace Inventory.API.Application.Products.ChangeProductPrice
{
    public class ChangeProductPriceCommandValidator : AbstractValidator<ChangeProductPriceCommand>
    {
        public ChangeProductPriceCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.NewPrice)
                .GreaterThan(0);
        }
    }
}
