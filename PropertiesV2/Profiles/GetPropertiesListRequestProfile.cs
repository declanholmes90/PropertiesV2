using AutoMapper;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Profiles
{
    public class GetPropertiesListRequestProfile : Profile
    {
        public GetPropertiesListRequestProfile()
        {
            CreateMap<GetPropertiesListRequest, GetPropertiesListQuery>();
        }
    }
}
