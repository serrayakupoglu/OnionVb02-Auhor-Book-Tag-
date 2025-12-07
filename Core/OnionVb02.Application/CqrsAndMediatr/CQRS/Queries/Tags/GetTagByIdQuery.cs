using MediatR;
using OnionVb02.Application.DTOClasses;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Tags
{
    public class GetTagByIdQuery : IRequest<TagDto>
    {
        public int Id { get; set; }
    }
}
