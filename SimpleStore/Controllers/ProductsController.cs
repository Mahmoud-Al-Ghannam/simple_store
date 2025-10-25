using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Brands.Commands.AddBrand;
using SimpleStore.Application.Features.Brands.Commands.AddOrUpdateBrandTranslations;
using SimpleStore.Application.Features.Brands.Commands.DeleteBrand;
using SimpleStore.Application.Features.Brands.Commands.UpdateBrand;
using SimpleStore.Application.Features.Products.Commands.AddOrUpdateProductTranslations;
using SimpleStore.Application.Features.Products.Commands.AddProduct;
using SimpleStore.Application.Features.Products.Commands.DeleteProduct;
using SimpleStore.Application.Features.Products.Commands.UpdateProduct;
using SimpleStore.Application.Features.Products.Queries.GetProduct;
using SimpleStore.Application.Features.Products.Queries.GetProducts;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/products")]
    public class ProductsController : Controller {

        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> AddProduct(AddProductCommand request) {
            return Ok(await _mediator.Send(request));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> DeleteProduct(int id) {
            await _mediator.Send(new DeleteProductCommand() { ProductId = id });
            return Ok();
        }

        [HttpPut]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> UpdateProduct(UpdateProductCommand request) {
            await _mediator.Send(request);
            return Ok();
        }


        [HttpGet("{id}/{with_details}")]
        public async Task<IActionResult> GetProduct(int id,bool with_details) {
            return Ok(await _mediator.Send(new GetProductQuery() { ProductId = id ,WithDetails = with_details }));
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(int page, int limit) {
            return Ok(await _mediator.Send(new GetProductsQuery() { Page = page, Limit = limit }));
        }

        [HttpPost("translations")]
        [Authorize(Roles = $"{CoreConstants.UserRoles.Admin},{CoreConstants.UserRoles.Seller}")]
        public async Task<IActionResult> AddOrUpdateProductTranslations(AddOrUpdateProductTranslationsCommand request) {
            await _mediator.Send(request);
            return Ok();
        }
    }
}
