using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Authors;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Authors
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand>
    {
        private readonly IAuthorManager _manager;

        public CreateAuthorCommandHandler(IAuthorManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            var dto = new AuthorDto
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Biography = request.Biography,
            };
            await _manager.CreateAsync(dto);
        }
    }
}
