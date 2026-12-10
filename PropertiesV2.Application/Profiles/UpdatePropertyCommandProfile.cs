using AutoMapper;
using PropertiesV2.Application.Activity.Commands;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Application.Profiles
{
    public class UpdatePropertyCommandProfile : Profile
    {
        public UpdatePropertyCommandProfile()
        {
            CreateMap<UpdatePropertyCommand, PropertyEntity>();
        }
    }
}
