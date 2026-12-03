using MediatR;

namespace blog.Application.Users.Queries.GetPendingChangeEmail
{
    public class GetPendingChangeEmailQuery : IRequest<GetPendingChangeEmailResponse?>
    {
        public Guid UserId { get; init; }
    }
}