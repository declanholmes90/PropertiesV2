using MediatR;
using PropertiesV2.Infrastructure.Entities;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, PropertyEntity?>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetPropertyByIdQueryHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<PropertyEntity?> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            return await _propertyRepository.GetPropertyByIdAsync(request.PropertyId);
        }
    }
}
