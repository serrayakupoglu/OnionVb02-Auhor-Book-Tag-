using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Books;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Books
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookDto>
    {
        private readonly IBookManager _manager;

        public GetBookByIdQueryHandler(IBookManager manager)
        {
            _manager = manager;
        }

        public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            return await _manager.GetByIdAsync(request.Id);
        }
    }
}
