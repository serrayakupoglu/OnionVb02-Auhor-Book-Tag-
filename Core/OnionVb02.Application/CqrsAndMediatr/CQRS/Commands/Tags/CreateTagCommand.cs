using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags
{
    public class CreateTagCommand : IRequest
    {
        public string TagName { get; set; }
    }
}
