using MediatR;
using PropertiesV2.Application.Dto;

namespace PropertiesV2.Application.Activity.Commands
{
    public class DeletePropertyCommand : IRequest
    {
        public required int PropertyId { get; set; }
    }
}
