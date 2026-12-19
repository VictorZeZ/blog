using blog.Api.Common;
using blog.Api.DTOs.Dashboard;
using blog.Application.Categories.Queries.GetCategoriesDailyReport;
using blog.Application.Dashboard.Queries.GetDashboardOverview;
using blog.Application.Posts.Queries.GetDashboardPosts;
using blog.Application.Posts.Queries.GetPostsDailyReport;
using blog.Application.Users.Commands.RevokeSession;
using blog.Application.Users.Queries.GetMySessions;
using blog.Application.Users.Queries.GetUsersDailyReport;
using blog.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace blog.Api.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true)]
    public class DashboardController(IMediator mediator) : ApiController(mediator)
    {
        [HttpGet]
        public async Task<IActionResult> GetDashboardOverview(CancellationToken ct)
        {
            var query = new GetDashboardOverviewQuery { ActorId = CurrentUserId };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("posts")]
        public async Task<IActionResult> GetPostsDailyReport([FromQuery] PostsReportRequest request, CancellationToken ct)
        {
            var query = new GetPostsDailyReportQuery
            {
                ActorId = CurrentUserId,
                From = request.From,
                To = request.To,
                CategoryId = request.CategoryId,
                AuthorId = request.AuthorId
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("posts/list")]
        public async Task<IActionResult> GetDashboardPosts([FromQuery] GetDashboardPostsRequest request, [FromQuery] PagedRequest paging, CancellationToken ct)
        {
            var query = new GetDashboardPostsQuery
            {
                ActorId = CurrentUserId,
                Term = request.Term,
                Paging = paging,
                SortBy = request.SortBy,
                Filter = request.Filter,
                CategoryId = request.CategoryId,
                AuthorId = request.AuthorId
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsersDailyReport([FromQuery] UsersReportRequest request, CancellationToken ct)
        {
            var query = new GetUsersDailyReportQuery
            {
                ActorId = CurrentUserId,
                From = request.From,
                To = request.To,
                EmailConfirmed = request.EmailConfirmed,
                TwoFactorEnabled = request.TwoFactorEnabled
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategoriesDailyReport([FromQuery] ReportDateRangeRequest request, CancellationToken ct)
        {
            var query = new GetCategoriesDailyReportQuery
            {
                ActorId = CurrentUserId,
                From = request.From,
                To = request.To
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetMySessions(CancellationToken ct)
        {
            var query = new GetMySessionsQuery
            {
                ActorId = CurrentUserId,
                CurrentSessionId = CurrentSessionIdOrNull
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpDelete("sessions/{sessionId:guid}")]
        public async Task<IActionResult> RevokeSession(Guid sessionId, CancellationToken ct)
        {
            var command = new RevokeSessionCommand
            {
                ActorId = CurrentUserId,
                SessionId = sessionId,
                CurrentSessionId = CurrentSessionIdOrNull
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }
    }
}