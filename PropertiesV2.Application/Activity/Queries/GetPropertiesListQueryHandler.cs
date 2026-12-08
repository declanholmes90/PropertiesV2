using MediatR;
using PropertiesV2.Infrastructure.Entities;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertiesListQueryHandler : IRequestHandler<GetPropertiesListQuery, IList<PropertyEntity>>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetPropertiesListQueryHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public Task<IList<PropertyEntity>> Handle(GetPropertiesListQuery request, CancellationToken cancellationToken)
        {
            return _propertyRepository.ListPropertiesAsync();
        }
    }
}
