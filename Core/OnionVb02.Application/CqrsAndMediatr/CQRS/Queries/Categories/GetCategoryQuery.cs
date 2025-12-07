using MediatR;
using OnionVb02.Application.DTOClasses;
using System.Collections.Generic;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Categories
{
    public class GetCategoryQuery : IRequest<List<CategoryDto>>
    {
    }
}
