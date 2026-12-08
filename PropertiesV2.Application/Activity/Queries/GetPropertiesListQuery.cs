using MediatR;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertiesListQuery : IRequest<IList<PropertyEntity>>
    {
        
    }
}
