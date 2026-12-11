using MediatR;
using PropertiesV2.Application.Dto;

namespace PropertiesV2.Application.Activity.Commands
{
    public class UpdatePropertyCommand : IRequest<PropertyDto>
    {
        public required int PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public required string Address { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
