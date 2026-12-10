using AutoMapper;
using MediatR;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Entities;
using PropertiesV2.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace PropertiesV2.Application.Activity.Commands
{
    public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, PropertyDto>
    {
        private IMapper _mapper;
        private IPropertyRepository _propertyRepository;

        public UpdatePropertyCommandHandler(IMapper mapper, IPropertyRepository propertyRepository)
        {
            _mapper = mapper;
            _propertyRepository = propertyRepository;
        }

        public async Task<PropertyDto> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<UpdatePropertyCommand, PropertyEntity>(request);
            var updatedEntity = await _propertyRepository.UpdatePropertyAsync(entity);
            return _mapper.Map<PropertyEntity, PropertyDto>(updatedEntity);
        }
    }
}
