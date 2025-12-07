using MediatR;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Tags
{
    public class RemoveTagCommandHandler : IRequestHandler<RemoveTagCommand>
    {
        private readonly ITagManager _manager;

        public RemoveTagCommandHandler(ITagManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(RemoveTagCommand request, CancellationToken cancellationToken)
        {
            await _manager.DeleteAsync(request.Id);
        }
    }
}
