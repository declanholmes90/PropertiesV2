using MediatR;
using PropertiesV2.Infrastructure.Repositories;

namespace PropertiesV2.Application.Activity.Commands
{
    public class DeletePropertyCommandHandler : IRequestHandler<DeletePropertyCommand>
    {
        private IPropertyRepository _propertyRepository;
        public DeletePropertyCommandHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }
        public async Task Handle(DeletePropertyCommand request, CancellationToken cancellationToken)
        {
            await _propertyRepository.DeletePropertyAsync(request.PropertyId);
        }
    }
}
