using blog.Domain.EmailVerifications.Enums;

namespace blog.Application.Users.Queries.GetPendingChangeEmail
{
    public class GetPendingChangeEmailResponse
    {
        public EmailVerificationPurpose Purpose { get; init; }
        public string NewEmail { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
    }
}