using AutoMapper;
using PropertiesV2.API.Requests;
using PropertiesV2.Application.Activity.Queries;

namespace PropertiesV2.API.Profiles
{
    public class GetPropertiesListProfile : Profile
    {
        public GetPropertiesListProfile()
        {
            CreateMap<GetPropertiesListRequest, GetPropertiesListQuery>();
        }
    }
}
