using FluentValidation;

namespace PropertiesV2.Application.Activity.Commands
{
    public class DeletePropertyCommandValidator : AbstractValidator<DeletePropertyCommand>
    {
        public DeletePropertyCommandValidator()
        {
            RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0.");
        }
    }
}
