using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Books;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Books
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand>
    {
        private readonly IBookManager _manager;

        public CreateBookCommandHandler(IBookManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var dto = new BookDto
            {
                Title = request.Title,
                Isbn = request.Isbn,
                PublishDate = request.PublishDate,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                TagId = request.TagId,
            };
            await _manager.CreateAsync(dto);
        }
    }
}
