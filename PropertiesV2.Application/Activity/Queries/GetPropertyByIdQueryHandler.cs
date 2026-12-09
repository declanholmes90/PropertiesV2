using AutoMapper;
using MediatR;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, PropertyDto?>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IMapper _mapper;

        public GetPropertyByIdQueryHandler(IPropertyRepository propertyRepository, IMapper mapper)
        {
            _propertyRepository = propertyRepository;
            _mapper = mapper;
        }

        public async Task<PropertyDto?> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            var propertyEntity = await _propertyRepository.GetPropertyByIdAsync(request.PropertyId);
            var propertyDto = propertyEntity is null ? null : _mapper.Map<PropertyDto>(propertyEntity);
            return propertyDto;
        }
    }
}
