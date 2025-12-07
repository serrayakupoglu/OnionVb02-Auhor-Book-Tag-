using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Authors;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Authors
{
    public class GetAuthorQueryHandler : IRequestHandler<GetAuthorQuery, List<AuthorDto>>
    {
        private readonly IAuthorManager _manager;

        public GetAuthorQueryHandler(IAuthorManager manager)
        {
            _manager = manager;
        }

        public async Task<List<AuthorDto>> Handle(GetAuthorQuery request, CancellationToken cancellationToken)
        {
            return await _manager.GetAllAsync();
        }
    }
}
