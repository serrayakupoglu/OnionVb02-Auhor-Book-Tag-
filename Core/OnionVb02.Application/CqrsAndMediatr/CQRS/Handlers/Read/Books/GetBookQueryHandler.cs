using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Books;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Books
{
    public class GetBookQueryHandler : IRequestHandler<GetBookQuery, List<BookDto>>
    {
        private readonly IBookManager _manager;

        public GetBookQueryHandler(IBookManager manager)
        {
            _manager = manager;
        }

        public async Task<List<BookDto>> Handle(GetBookQuery request, CancellationToken cancellationToken)
        {
            return await _manager.GetAllAsync();
        }
    }
}
