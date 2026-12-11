using MediatR;

namespace PropertiesV2.Application.Activity.Commands
{
    public class DeletePropertyCommand : IRequest
    {
        public int PropertyId { get; set; }
    }
}
