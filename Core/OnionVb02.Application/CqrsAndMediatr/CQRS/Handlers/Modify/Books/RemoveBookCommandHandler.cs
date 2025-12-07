using MediatR;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Books;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Books
{
    public class RemoveBookCommandHandler : IRequestHandler<RemoveBookCommand>
    {
        private readonly IBookManager _manager;

        public RemoveBookCommandHandler(IBookManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(RemoveBookCommand request, CancellationToken cancellationToken)
        {
            await _manager.DeleteAsync(request.Id);
        }
    }
}
