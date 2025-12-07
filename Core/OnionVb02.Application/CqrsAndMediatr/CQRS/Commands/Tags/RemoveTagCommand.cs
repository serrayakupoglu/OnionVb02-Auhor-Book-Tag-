using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags
{
    public class RemoveTagCommand : IRequest
    {
        public int Id { get; set; }
    }
}
