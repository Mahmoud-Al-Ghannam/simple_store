using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Users.Commands.LoginUser;
using SimpleStore.Application.Features.Users.Commands.UpdatePassword;
using SimpleStore.Application.Features.Users.Commands.UpdateUser;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/users")]
    public class UsersController : Controller {

        private readonly IMediator _mediator;

        public UsersController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser(LoginUserCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateCurrentUser(UpdateCurrentUserCommand request) {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpPut("change-password/me")]
        [Authorize]
        public async Task<IActionResult> UpdatePassword(UpdatePasswordCommand request) {
            await _mediator.Send(request);
            return Ok();
        }
    }
}
