using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Categories
{
    public class CreateCategoryCommand : IRequest
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
