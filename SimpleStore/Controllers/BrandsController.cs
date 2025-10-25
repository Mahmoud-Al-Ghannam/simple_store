using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Brands.Commands.AddBrand;
using SimpleStore.Application.Features.Brands.Commands.AddOrUpdateBrandTranslations;
using SimpleStore.Application.Features.Brands.Commands.DeleteBrand;
using SimpleStore.Application.Features.Brands.Commands.UpdateBrand;
using SimpleStore.Application.Features.Brands.Queries.GetBrand;
using SimpleStore.Application.Features.Brands.Queries.GetBrands;
using SimpleStore.Application.Features.Categories.Commands.AddCategory;
using SimpleStore.Application.Features.Categories.Commands.AddOrUpdateCategoryTranslations;
using SimpleStore.Application.Features.Categories.Commands.DeleteCategory;
using SimpleStore.Application.Features.Categories.Queries.GetCategories;
using SimpleStore.Application.Features.Categories.Queries.GetCategory;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/brands")]
    public class BrandsController : Controller {

        private readonly IMediator _mediator;

        public BrandsController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> AddBrand(AddBrandCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpPost("translations")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> AddOrUpdateBrandTranslations(AddOrUpdateBrandTranslationsCommand request) {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpPut]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> UpdateBrand(UpdateBrandCommand request) {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> DeleteBrand(int id) {
            await _mediator.Send(new DeleteBrandCommand() { BrandId = id });
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrand(int id) {
            return Ok(await _mediator.Send(new GetBrandQuery() { BrandId = id }));
        }

        [HttpGet]
        public async Task<IActionResult> GetBrands (int page, int limit) {
            return Ok(await _mediator.Send(new GetBrandsQuery() { Page = page, Limit = limit }));
        }
    }
}
