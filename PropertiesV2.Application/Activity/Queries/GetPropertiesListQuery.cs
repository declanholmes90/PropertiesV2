using MediatR;
using PropertiesV2.Application.Dto;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertiesListQuery : IRequest<IList<PropertyDto>>
    {
        
    }
}
