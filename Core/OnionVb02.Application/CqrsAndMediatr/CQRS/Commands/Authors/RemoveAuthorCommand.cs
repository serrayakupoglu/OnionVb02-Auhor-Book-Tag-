using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Authors
{
    public class RemoveAuthorCommand : IRequest
    {
        public int Id { get; set; }
    }
}
