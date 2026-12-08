using AutoMapper;
using MediatR;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertiesListQueryHandler : IRequestHandler<GetPropertiesListQuery, IList<PropertyDto>>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IMapper _mapper;

        public GetPropertiesListQueryHandler(IPropertyRepository propertyRepository, IMapper mapper)
        {
            _propertyRepository = propertyRepository;
            _mapper = mapper;
        }

        public async Task<IList<PropertyDto>> Handle(GetPropertiesListQuery request, CancellationToken cancellationToken)
        {
            var propertyEntitiesList = await _propertyRepository.ListPropertiesAsync();
            var propertyDtoList = _mapper.Map<IList<PropertyDto>>(propertyEntitiesList);
            return propertyDtoList;
        }
    }
}
