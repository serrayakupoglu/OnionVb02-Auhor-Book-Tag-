using MediatR;
using OnionVb02.Application.DTOClasses;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Categories
{
    public class GetCategoryByIdQuery : IRequest<CategoryDto>
    {
        public int Id { get; set; }
    }
}
