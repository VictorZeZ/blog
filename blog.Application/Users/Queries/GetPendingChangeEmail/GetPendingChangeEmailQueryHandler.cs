using blog.Domain.EmailVerifications.Enums;
using blog.Domain.EmailVerifications.Repository;
using blog.Domain.Users.Types;
using MediatR;

namespace blog.Application.Users.Queries.GetPendingChangeEmail
{
    public class GetPendingChangeEmailQueryHandler(IEmailVerificationRepository emailVerificationRepository) : IRequestHandler<GetPendingChangeEmailQuery, GetPendingChangeEmailResponse?>
    {
        public async Task<GetPendingChangeEmailResponse?> Handle(GetPendingChangeEmailQuery request, CancellationToken cancellationToken)
        {
            var verification = await emailVerificationRepository.GetActiveByUserIdAsync(
                new UserId(request.UserId),
                [EmailVerificationPurpose.ChangeEmail, EmailVerificationPurpose.ConfirmNewEmail],
                cancellationToken);

            if (verification is null || !verification.IsValid())
                return null;

            return new GetPendingChangeEmailResponse
            {
                Purpose = verification.Purpose,
                NewEmail = verification.TargetEmail!,
                ExpiresAt = verification.ExpiresAt
            };
        }
    }
}