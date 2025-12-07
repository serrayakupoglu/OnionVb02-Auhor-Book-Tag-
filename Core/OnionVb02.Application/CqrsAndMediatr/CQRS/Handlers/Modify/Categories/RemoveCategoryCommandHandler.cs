using MediatR;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Categories;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Categories
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand>
    {
        private readonly ICategoryManager _manager;

        public RemoveCategoryCommandHandler(ICategoryManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            await _manager.DeleteAsync(request.Id);
        }
    }
}
