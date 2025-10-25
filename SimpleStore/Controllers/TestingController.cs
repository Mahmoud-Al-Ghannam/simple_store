using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Core.Constants.Enums;
using System.Text.RegularExpressions;

namespace SimpleStore.Controllers
{

    [ApiController]
    [Route("/api/testing")]
    public class TestingController : Controller {

        [HttpGet]
        public IActionResult Test(string str) {
            return Ok(Regex.IsMatch(str, @"^[a-zA-Z0-9_]+$"));
        }
    }
}
