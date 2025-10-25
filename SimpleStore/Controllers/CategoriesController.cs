using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Categories.Commands.AddCategory;
using SimpleStore.Application.Features.Categories.Commands.AddOrUpdateCategoryTranslations;
using SimpleStore.Application.Features.Categories.Commands.DeleteCategory;
using SimpleStore.Application.Features.Categories.Queries.GetCategories;
using SimpleStore.Application.Features.Categories.Queries.GetCategory;
using SimpleStore.Application.Features.Languages.Commands.AddLanguage;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers
{

    [ApiController]
    [Route("/api/categories")]
    public class CategoriesController : Controller
    {

        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> AddCategory(AddCategoryCommand request) { 
            return Ok(await _mediator.Send(request));
        }

        [HttpPost("translations")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> AddOrUpdateCategoryTranslations(AddOrUpdateCategoryTranslationsCommand request) {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpGet ("{id}")]

        public async Task<IActionResult> GetCategory(int id) {
            return Ok(await _mediator.Send(new GetCategoryQuery() { CategoryId = id }));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> DeleteCategory(int id) {
            await _mediator.Send(new DeleteCategoryCommand() { CategoryId = id });
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories(int page,int limit) {
            return Ok(await _mediator.Send(new GetCategoriesQuery() { Page = page, Limit = limit }));
        }
    }
}
