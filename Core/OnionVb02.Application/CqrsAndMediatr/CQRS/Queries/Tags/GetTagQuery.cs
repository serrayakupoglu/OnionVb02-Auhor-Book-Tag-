using MediatR;
using OnionVb02.Application.DTOClasses;
using System.Collections.Generic;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Tags
{
    public class GetTagQuery : IRequest<List<TagDto>>
    {
    }
}
