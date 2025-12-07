using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Tags
{
    public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand>
    {
        private readonly ITagManager _manager;

        public UpdateTagCommandHandler(ITagManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var dto = new TagDto
            {
                Id = request.Id,
                TagName = request.TagName,
            };
            await _manager.UpdateAsync(dto);
        }
    }
}
