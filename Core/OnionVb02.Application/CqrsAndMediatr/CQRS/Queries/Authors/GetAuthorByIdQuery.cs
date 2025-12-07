using MediatR;
using OnionVb02.Application.DTOClasses;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Authors
{
    public class GetAuthorByIdQuery : IRequest<AuthorDto>
    {
        public int Id { get; set; }
    }
}
