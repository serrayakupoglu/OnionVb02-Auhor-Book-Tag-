using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Categories
{
    public class RemoveCategoryCommand : IRequest
    {
        public int Id { get; set; }
    }
}
