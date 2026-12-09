using FluentValidation;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertyByIdValidator : AbstractValidator<GetPropertyByIdQuery>
    {
        public GetPropertyByIdValidator()
        {
            RuleFor(x => x.PropertyId).GreaterThanOrEqualTo(0).WithMessage("PropertyId is required.");
        }
    }
}
