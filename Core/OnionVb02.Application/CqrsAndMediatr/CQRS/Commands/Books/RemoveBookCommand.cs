using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Books
{
    public class RemoveBookCommand : IRequest
    {
        public int Id { get; set; }
    }
}
