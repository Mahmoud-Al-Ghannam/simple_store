using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Languages.Commands.DeleteLanguage;
using SimpleStore.Application.Features.ProductOptionImages.Commands.AddProductOptionImage;
using SimpleStore.Application.Features.ProductOptionImages.Commands.DeleteProductOptionImage;
using SimpleStore.Application.Features.ProductOptions.Commands.AddProductOption;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/product-option-images")]
    public class ProductOptionImagesController : Controller {

        private readonly IMediator _mediator;

        public ProductOptionImagesController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> AddProductOptionImage(AddProductOptionImageCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> DeleteProductOptionImage(int id) {
            await _mediator.Send(new DeleteProductOptionImageCommand() { ProductOptionImageId = id });
            return Ok();
        }
    }
}
