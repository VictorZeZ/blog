using blog.Api.Common;
using blog.Api.DTOs.Categories;
using blog.Api.DTOs.Posts;
using blog.Api.DTOs.Users;
using blog.Application.Categories.Queries.GetCategories;
using blog.Application.Posts.Commands.ChangePostStatus;
using blog.Application.Posts.Queries.GetAllPosts;
using blog.Application.Posts.Queries.GetPendingApprovalPosts;
using blog.Application.Users.Commands.BanUser;
using blog.Application.Users.Commands.ChangeUserLevel;
using blog.Application.Users.Queries.GetUserDetails;
using blog.Application.Users.Queries.GetUsers;
using blog.Domain.Common;
using blog.Domain.Posts.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace blog.Api.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true)]
    public class AdminController(IMediator mediator) : ApiController(mediator)
    {
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersRequest request, [FromQuery] PagedRequest paging, CancellationToken ct)
        {
            var query = new GetUsersQuery
            {
                ActorId = CurrentUserId,
                Term = request.Term,
                Paging = paging,
                SortBy = request.SortBy,
                Filter = request.Filter,
                Banned = request.Banned,
                Deleted = request.Deleted,
                EmailConfirmed = request.EmailConfirmed,
                TwoFactorEnabled = request.TwoFactorEnabled
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("users/{targetUserId:guid}")]
        public async Task<IActionResult> GetUserDetails(Guid targetUserId, CancellationToken ct)
        {
            var query = new GetUserDetailsQuery
            {
                ActorId = CurrentUserId,
                TargetUserId = targetUserId
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpPut("users/{targetUserId:guid}/ban")]
        public async Task<IActionResult> BanUser(Guid targetUserId, [FromBody] BanUserRequest request, CancellationToken ct)
        {
            var command = new BanUserCommand
            {
                ActorId = CurrentUserId,
                TargetUserId = targetUserId,
                IsBanned = request.IsBanned
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPut("users/{targetUserId:guid}/level")]
        public async Task<IActionResult> ChangeUserLevel(Guid targetUserId, [FromBody] ChangeUserLevelRequest request, CancellationToken ct)
        {
            var command = new ChangeUserLevelCommand
            {
                ActorId = CurrentUserId,
                TargetUserId = targetUserId,
                Level = request.Level
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories([FromQuery] GetCategoriesRequest request, [FromQuery] PagedRequest paging, CancellationToken ct)
        {
            var query = new GetCategoriesQuery
            {
                ActorId = CurrentUserId,
                Term = request.Term,
                Paging = paging,
                SortBy = request.SortBy,
                Deleted = request.Deleted,
                PostStatuses = request.PostStatuses
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("posts")]
        public async Task<IActionResult> GetAllPosts([FromQuery] GetAllPostsRequest request, [FromQuery] PagedRequest paging, CancellationToken ct)
        {
            var query = new GetAllPostsQuery
            {
                ActorId = CurrentUserId,
                Paging = paging,
                SortBy = request.SortBy,
                Filter = request.Filter
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpGet("posts/pending")]
        public async Task<IActionResult> GetPendingApprovalPosts([FromQuery] PagedRequest paging, [FromQuery] PostSortBy sortBy = PostSortBy.Newest, CancellationToken ct = default)
        {
            var query = new GetPendingApprovalPostsQuery
            {
                ActorId = CurrentUserId,
                Paging = paging,
                SortBy = sortBy
            };

            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpPut("posts/{postId:guid}/status")]
        public async Task<IActionResult> ChangePostStatus(Guid postId, [FromBody] ChangePostStatusRequest request, CancellationToken ct)
        {
            var command = new ChangePostStatusCommand
            {
                ActorId = CurrentUserId,
                PostId = postId,
                Action = request.Action
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }
    }
}