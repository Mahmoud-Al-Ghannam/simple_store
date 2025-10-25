using MediatR;
using Microsoft.EntityFrameworkCore.Metadata;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs;
using SimpleStore.Application.DTOs.RequestLog;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.RequestLogs.Queries.GetRequestLog {
    public class GetRequestLogQueryHandler : IRequestHandler<GetRequestLogQuery, RequestLogDTO> {
        
        private readonly IUnitOfWork _unitOfWork;

        public GetRequestLogQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestLogDTO> Handle(GetRequestLogQuery request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.RequestLogs.DoesRequestLogExistsAsync(request.RequestLogId)) {
                throw new NotFoundEntityException(nameof(RequestLog), nameof(RequestLog.RequestLogId), request.RequestLogId.ToString());
            }

            var log = await _unitOfWork.RequestLogs.GetRequestLogAsync(request.RequestLogId);
            if (log == null) throw new LoadingDataFromDatabaseException();

            var logDTO = new RequestLogDTO() {
                RequestLogId = log.RequestLogId,
                CreatedAt = log.CreatedAt,
                Endpoint = log.Endpoint,
                ProcessingTimeMS = log.ProcessingTimeMS,
                RequestBody = log.RequestBody,
                RequestHeaders = log.RequestHeaders,
                RequestType = log.RequestType,
                ResponseBody = log.ResponseBody,
                ResponseHeaders = log.ResponseHeaders,
                StatusCode = log.StatusCode,
                UserId = log.UserId,
                Username = log.User?.Username
            };

            return logDTO;
        }
    }
}
