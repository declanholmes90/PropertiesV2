using MediatR;
using PropertiesV2.Application.Dto;

namespace PropertiesV2.Application.Activity.Commands
{
    public class CreatePropertyCommand : IRequest<PropertyDto>
    {
        public string? PropertyName { get; set; }
        public required string Address { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
