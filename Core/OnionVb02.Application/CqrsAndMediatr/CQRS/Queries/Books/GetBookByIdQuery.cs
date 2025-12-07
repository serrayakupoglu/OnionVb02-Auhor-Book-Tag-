using MediatR;
using OnionVb02.Application.DTOClasses;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Books
{
    public class GetBookByIdQuery : IRequest<BookDto>
    {
        public int Id { get; set; }
    }
}
