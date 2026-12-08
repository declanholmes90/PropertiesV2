using MediatR;
using PropertiesV2.Application.Dto;

namespace PropertiesV2.Application.Activity.Queries
{
    public class GetPropertyByIdQuery : IRequest<PropertyDto?>
    {
        public int PropertyId { get; set; }
    }
}
