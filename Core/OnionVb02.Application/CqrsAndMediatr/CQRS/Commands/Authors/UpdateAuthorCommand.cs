using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Authors
{
    public class UpdateAuthorCommand : IRequest
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
    }
}
