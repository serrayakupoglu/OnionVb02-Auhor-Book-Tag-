using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Categories;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Categories
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly ICategoryManager _manager;

        public UpdateCategoryCommandHandler(ICategoryManager manager)
        {
            _manager = manager;
        }

        public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var dto = new CategoryDto
            {
                Id = request.Id,
                CategoryName = request.CategoryName,
                Description = request.Description,
            };
            await _manager.UpdateAsync(dto);
        }
    }
}
