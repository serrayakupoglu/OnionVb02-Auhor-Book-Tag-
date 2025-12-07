using MediatR;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.Categories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Categories
{
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, List<CategoryDto>>
    {
        private readonly ICategoryManager _manager;

        public GetCategoryQueryHandler(ICategoryManager manager)
        {
            _manager = manager;
        }

        public async Task<List<CategoryDto>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _manager.GetAllAsync();
        }
    }
}
