using blog.Domain.Users.Enums;

namespace blog.Domain.Users.Common
{
    public sealed record UserWithPostCount(Guid Id, string Email, string FullName, UserLevel Level, bool IsBanned, bool IsDeleted, bool IsEmailConfirmed, bool TwoFactorEnabled, DateTime CreatedAt, int PublishedPostsCount);
}