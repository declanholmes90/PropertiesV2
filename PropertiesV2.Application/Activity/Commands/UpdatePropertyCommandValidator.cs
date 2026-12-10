using FluentValidation;

namespace PropertiesV2.Application.Activity.Commands
{
    public class UpdatePropertyCommandValidator : AbstractValidator<UpdatePropertyCommand>
    {
        public UpdatePropertyCommandValidator()
        {
            RuleFor(x => x.PropertyId).GreaterThanOrEqualTo(0).WithMessage("PropertyId must be greater than 0.");
            RuleFor(x => x.Address).NotEmpty().WithMessage("Address is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        }
    }
}
