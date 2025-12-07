using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Tags;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Tags
{
    public class GetTagQueryHandler : IRequestHandler<GetTagQuery, List<TagDto>>
    {
        private readonly ITagManager _manager;

        public GetTagQueryHandler(ITagManager manager)
        {
            _manager = manager;
        }

        public async Task<List<TagDto>> Handle(GetTagQuery request, CancellationToken cancellationToken)
        {
            return await _manager.GetAllAsync();
        }
    }
}
