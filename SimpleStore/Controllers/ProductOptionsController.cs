using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Brands.Commands.UpdateBrand;
using SimpleStore.Application.Features.ProductOptions.Commands.AddProductOption;
using SimpleStore.Application.Features.ProductOptions.Commands.DeleteProductOption;
using SimpleStore.Application.Features.ProductOptions.Commands.UpdateProductOption;
using SimpleStore.Application.Features.Products.Commands.DeleteProduct;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {


    [ApiController]
    [Route("/api/product-options")]
    public class ProductOptionsController : Controller {

        private readonly IMediator _mediator;

        public ProductOptionsController(IMediator mediator) {
            _mediator = mediator;
        }


        [HttpPost]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> AddProductOption(AddProductOptionCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpPut]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> UpdateProductOption(UpdateProductOptionCommand request) {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> DeleteProductOption(int id) {
            await _mediator.Send(new DeleteProductOptionCommand() { ProductOptionId = id });
            return Ok();
        }
    }
}
