using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Tags
{
    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand>
    {
        private readonly ITagManager _manager;

        public CreateTagCommandHandler(ITagManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            var dto = new TagDto
            {
                TagName = request.TagName,
            };
            await _manager.CreateAsync(dto);
        }
    }
}
