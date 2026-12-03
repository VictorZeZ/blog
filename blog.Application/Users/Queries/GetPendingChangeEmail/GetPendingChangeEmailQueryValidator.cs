using FluentValidation;

namespace blog.Application.Users.Queries.GetPendingChangeEmail
{
    public class GetPendingChangeEmailQueryValidator : AbstractValidator<GetPendingChangeEmailQuery>
    {
        public GetPendingChangeEmailQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty();
        }
    }
}