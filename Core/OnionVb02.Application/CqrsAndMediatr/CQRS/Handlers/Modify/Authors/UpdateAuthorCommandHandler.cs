using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Authors;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Authors
{
    public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand>
    {
        private readonly IAuthorManager _manager;

        public UpdateAuthorCommandHandler(IAuthorManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
        {
            var dto = new AuthorDto
            {
                Id = request.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Biography = request.Biography,
            };
            await _manager.UpdateAsync(dto);
        }
    }
}
