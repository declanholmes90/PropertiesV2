using AutoMapper;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Profiles
{
    public class GetPropertyByIdProfile : Profile
    {
        public GetPropertyByIdProfile()
        {
            CreateMap<GetPropertyByIdRequest, GetPropertyByIdQuery>();
        }
    }
}
