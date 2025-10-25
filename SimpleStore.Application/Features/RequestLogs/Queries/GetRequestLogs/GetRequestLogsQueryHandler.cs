using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Application.DTOs.RequestLog;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLogs {
    public class GetRequestLogsQueryHandler : IRequestHandler<GetRequestLogsQuery, IEnumerable<ShortRequestLogDTO>> {

        private readonly IUnitOfWork _unitOfWork;

        public GetRequestLogsQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ShortRequestLogDTO>> Handle(GetRequestLogsQuery request, CancellationToken cancellationToken) {
            IEnumerable<RequestLog> logs = await _unitOfWork.RequestLogs.GetRequestLogsAsync(request.Page, request.Limit, request.Username, request.RequestType, request.StatusCode, request.Endpoint);
            return logs.Select(log => new ShortRequestLogDTO {
                RequestLogId = log.RequestLogId,
                CreatedAt = log.CreatedAt,
                Endpoint = log.Endpoint,
                StatusCode = log.StatusCode,
                RequestType = log.RequestType,
                ProcessingTimeMS = log.ProcessingTimeMS,
                UserId = log.UserId,
                Username = log.User?.Username
            });
        }
    }
}
