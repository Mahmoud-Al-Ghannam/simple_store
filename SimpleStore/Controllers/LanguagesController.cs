using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Languages.Commands.AddLanguage;
using SimpleStore.Application.Features.Languages.Commands.DeleteLanguage;
using SimpleStore.Application.Features.Languages.Commands.UpdateLanguage;
using SimpleStore.Application.Features.Languages.Queries.GetLanguages;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/languages")]
    public class LanguagesController : ControllerBase {
        private readonly IMediator _mediator;

        public LanguagesController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetLanguages() {
            return Ok(await _mediator.Send(new GetLanguagesQuery()));
        }

        [HttpPost]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> AddLanguage(AddLanguageCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> DeleteLanguage(int id) {
            await _mediator.Send(new DeleteLanguageCommand() { LanguageId = id });
            return Ok();
        }


        [HttpPut()]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> UpdateLanguage(UpdateLanguageCommand request) {
            await _mediator.Send(request);
            return Ok();
        }
    }
}
