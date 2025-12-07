using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Books;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Books
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
    {
        private readonly IBookManager _manager;

        public UpdateBookCommandHandler(IBookManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var dto = new BookDto
            {
                Id = request.Id,
                Title = request.Title,
                Isbn = request.Isbn,
                PublishDate = request.PublishDate,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                TagId = request.TagId,
            };
            await _manager.UpdateAsync(dto);
        }
    }
}
