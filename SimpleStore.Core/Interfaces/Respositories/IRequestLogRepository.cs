using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IRequestLogRepository {
        public Task AddRequestLogAsync (RequestLog requestLog);
        public Task<IEnumerable<RequestLog>> GetRequestLogsAsync (int page,int limit, string? username = null, string? requestType = null, int? statusCode = null, string? endpoint = null);
        public Task<RequestLog?> GetRequestLogAsync (int requestLogId);
        public Task<bool> DoesRequestLogExistsAsync (int requestLogId);
    }
}
