using AutoMapper;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Commands;

namespace PropertiesV2.API.Profiles
{
    public class CreatePropertyRequestProfile : Profile
    {
        public CreatePropertyRequestProfile()
        {
            CreateMap<CreatePropertyRequest, CreatePropertyCommand>();
        }
    }
}
