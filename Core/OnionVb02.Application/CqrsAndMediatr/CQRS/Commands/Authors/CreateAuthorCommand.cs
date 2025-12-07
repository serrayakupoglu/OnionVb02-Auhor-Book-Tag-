using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.Authors
{
    public class CreateAuthorCommand : IRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
    }
}
