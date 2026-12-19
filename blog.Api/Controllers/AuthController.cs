using blog.Api.Common;
using blog.Api.DTOs.Users;
using blog.Application.Users.Commands.ConfirmEmail;
using blog.Application.Users.Commands.ConfirmLogin;
using blog.Application.Users.Commands.ForgotPassword;
using blog.Application.Users.Commands.Login;
using blog.Application.Users.Commands.Logout;
using blog.Application.Users.Commands.RefreshToken;
using blog.Application.Users.Commands.Register;
using blog.Application.Users.Commands.ResendLoginVerificationCode;
using blog.Application.Users.Commands.ResendRegistrationCode;
using blog.Application.Users.Commands.ResendResetPasswordCode;
using blog.Application.Users.Commands.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace blog.Api.Controllers
{
    [ResponseCache(NoStore = true)]
    public class AuthController(IMediator mediator) : ApiController(mediator)
    {
        [HttpPost("register")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            var command = new RegisterCommand
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Password = request.Password
            };

            var result = await Mediator.Send(command, ct);
            return CreatedAtAction(nameof(Register), result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var command = new LoginCommand
            {
                Email = request.Email,
                Password = request.Password,
                DeviceInfo = Request.Headers.UserAgent.ToString()
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken ct)
        {
            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken ct)
        {
            var command = new RefreshTokenCommand
            {
                RefreshToken = request.RefreshToken,
                DeviceInfo = Request.Headers.UserAgent.ToString()
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("confirm-email")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken ct)
        {
            var command = new ConfirmEmailCommand
            {
                Email = request.Email,
                Code = request.Code,
                DeviceInfo = Request.Headers.UserAgent.ToString()
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("confirm-login")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ConfirmLogin([FromBody] ConfirmLoginRequest request, CancellationToken ct)
        {
            var command = new ConfirmLoginCommand
            {
                ChallengeId = request.ChallengeId,
                Code = request.Code,
                DeviceInfo = Request.Headers.UserAgent.ToString()
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
        {
            var command = new ForgotPasswordCommand
            {
                Email = request.Email
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
        {
            var command = new ResetPasswordCommand
            {
                Email = request.Email,
                Code = request.Code,
                NewPassword = request.NewPassword
            };

            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("resend-registration-code")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ResendRegistrationCode([FromBody] ResendRegistrationCodeRequest request, CancellationToken ct)
        {
            var command = new ResendRegistrationCodeCommand { Email = request.Email };
            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("resend-reset-password-code")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ResendResetPasswordCode([FromBody] ResendResetPasswordCodeRequest request, CancellationToken ct)
        {
            var command = new ResendResetPasswordCodeCommand { Email = request.Email };
            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("resend-login-code")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> ResendLoginVerificationCode([FromBody] ResendLoginVerificationCodeRequest request, CancellationToken ct)
        {
            var command = new ResendLoginVerificationCodeCommand { ChallengeId = request.ChallengeId };
            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }
    }
}
