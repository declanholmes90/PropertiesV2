using AutoMapper;
using PropertiesV2.API.Commands;
using PropertiesV2.API.Requests;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.API.Profiles
{
    public class CreatePropertyCommandProfile : Profile
    {
        public CreatePropertyCommandProfile()
        {
            CreateMap<CreatePropertyRequest, CreatePropertyCommand>();
            CreateMap<CreatePropertyCommand, PropertyEntity>();
        }
    }
}
