using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Categories;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Categories
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand>
    {
        private readonly ICategoryManager _manager;

        public CreateCategoryCommandHandler(ICategoryManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var dto = new CategoryDto
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
            };
            await _manager.CreateAsync(dto);
        }
    }
}
