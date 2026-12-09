using AutoMapper;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Application.Profiles
{
    public class PropertyEntityProfile : Profile
    {
        public PropertyEntityProfile() 
        {
            CreateMap<PropertyEntity, PropertyDto>();
            CreateMap<PropertyDto, PropertyEntity>();
        }
    }
}
