using AutoMapper;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Profiles
{
    public class GetPropertyByIdRequestProfile : Profile
    {
        public GetPropertyByIdRequestProfile()
        {
            CreateMap<GetPropertyByIdRequest, GetPropertyByIdQuery>();
        }
    }
}
