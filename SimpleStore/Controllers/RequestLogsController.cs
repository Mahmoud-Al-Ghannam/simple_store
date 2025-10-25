using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Application.Features.Brands.Queries.GetBrands;
using SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLog;
using SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLogs;
using SimpleStore.Core.Constants;

namespace SimpleStore.Controllers {

    [ApiController]
    [Route("/api/request-logs")]
    public class RequestLogsController : Controller {
        private readonly IMediator _mediator;

        public RequestLogsController(IMediator mediator) {
            _mediator = mediator;
        }


        [HttpGet]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> GetRequestLogs(int page, int limit, string? username = null, string? requestType = null, int? statusCode = null, string? endpoint = null) {
            var result = await _mediator.Send(new GetRequestLogsQuery() { 
                Page = page, 
                Limit = limit,
                Username=username ,
                RequestType = requestType,
                StatusCode = statusCode,
                Endpoint = endpoint
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = CoreConstants.UserRoles.Admin)]
        public async Task<IActionResult> GetRequestLog(int id) {
            return Ok(await _mediator.Send(new GetRequestLogQuery { RequestLogId = id }));
        }
    }
}
