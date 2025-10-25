using MediatR;
using SimpleStore.Application.DTOs.RequestLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLogs {
    public class GetRequestLogsQuery : IRequest<IEnumerable<ShortRequestLogDTO>>{
        public int Page { get; set; }
        public int Limit { get; set; }
        public string? Username { get; set; }
        public string? RequestType { get; set; }
        public int? StatusCode { get; set; }
        public string? Endpoint { get; set; }
    }
}
