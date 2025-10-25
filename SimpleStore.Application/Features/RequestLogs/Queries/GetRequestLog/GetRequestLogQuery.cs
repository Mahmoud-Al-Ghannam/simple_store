using MediatR;
using SimpleStore.Application.DTOs.RequestLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLog {
    public class GetRequestLogQuery : IRequest<RequestLogDTO>{
        public int RequestLogId { get; set; }
    }
}
