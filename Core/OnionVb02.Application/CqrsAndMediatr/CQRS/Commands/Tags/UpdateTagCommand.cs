using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Tags
{
    public class UpdateTagCommand : IRequest
    {
        public int Id { get; set; }
        public string TagName { get; set; }
    }
}
