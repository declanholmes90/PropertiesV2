using AutoMapper;
using PropertiesV2.Application.Dto;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Application.Activity.Queries
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<PropertyEntity, PropertyDto>();
        }
    }
}
