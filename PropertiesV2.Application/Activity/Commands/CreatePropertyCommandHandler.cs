using AutoMapper;
using MediatR;
using PropertiesV2.API.Commands;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Entities;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Commands
{
    public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, PropertyDto>
    {
        private IMapper _mapper;
        private IPropertyRepository _propertyRepository;

        public CreatePropertyCommandHandler(IMapper mapper, IPropertyRepository propertyRepository)
        {
            _mapper = mapper;
            _propertyRepository = propertyRepository;
        }

        public async Task<PropertyDto> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<CreatePropertyCommand, PropertyEntity>(request);
            var createdEntity = await _propertyRepository.CreatePropertyAsync(entity);
            return _mapper.Map<PropertyEntity, PropertyDto>(createdEntity);
        }
    }
}
