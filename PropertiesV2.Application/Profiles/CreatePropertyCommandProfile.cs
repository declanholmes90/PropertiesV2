using AutoMapper;
using PropertiesV2.Application.Activity.Commands;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Application.Profiles
{
    public class CreatePropertyCommandProfile : Profile
    {
        public CreatePropertyCommandProfile()
        {
            CreateMap<CreatePropertyCommand, PropertyEntity>();
        }   
    }
}
