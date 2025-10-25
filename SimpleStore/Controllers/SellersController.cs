using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Brands.Commands.AddBrand;
using SimpleStore.Application.Features.Sellers.Commands.SignUpSeller;
using SimpleStore.Application.Features.Users.Commands.LoginUser;
using SimpleStore.Application.Features.Users.Commands.UpdateUser;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers
{

    [ApiController]
    [Route("/api/sellers")]
    public class SellersController : Controller {
        
        private readonly IMediator _mediator;
        public SellersController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpPost("sign-up")]
        public async Task<IActionResult> SignUpSeller(SignUpSellerCommand request) {
            return Ok(await _mediator.Send(request));
        }
    }
}
