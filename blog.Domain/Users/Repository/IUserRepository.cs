using blog.Domain.Common;
using blog.Domain.Common.Enum;
using blog.Domain.Common.Settings;
using blog.Domain.Posts.Common;
using blog.Domain.Users.Common;
using blog.Domain.Users.Entities;
using blog.Domain.Users.Enums;
using blog.Domain.Users.Types;

namespace blog.Domain.Users.Repository
{
    public interface IUserRepository
    {
        // Read
        Task<User?> GetByIdAsync(UserId id, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<PagedResult<UserWithPostCount>> GetAllAsync(PagedRequest paging, UserSortBy sortBy, UserFilter filter, TriStateFilter banned, TriStateFilter deleted, TriStateFilter emailConfirmed, TriStateFilter twoFactorEnabled, string? term = null, CancellationToken ct = default);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default); Task<UserOverviewCounts> GetOverviewCountsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<UserDailyCount>> GetDailyActivityReportAsync(DateOnly from, DateOnly to, TriStateFilter emailConfirmed, TriStateFilter twoFactorEnabled, CancellationToken ct = default);
        Task<PagedResult<UserSearchResult>> SearchAsync(PagedRequest paging, string term, bool isElevatedActor, CancellationToken ct = default);

        // Write
        Task AddAsync(User user, CancellationToken ct = default);
        void Update(User user);
        void SoftDelete(User user);
        Task<DateTime?> RegisterPasswordAttemptAsync(UserId id, AccountLockoutSettings settings, CancellationToken ct = default);
    }
}