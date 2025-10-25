using Microsoft.EntityFrameworkCore;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class RequestLogRepository : IRequestLogRepository {

        private readonly ApplicationDbContext _dbContext;
        public RequestLogRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddRequestLogAsync(RequestLog requestLog) {
            requestLog.RequestLogId = 0;
            await _dbContext.AddAsync(requestLog);
        }

        public async Task<bool> DoesRequestLogExistsAsync(int requestLogId) {
            return await _dbContext.RequestLogs.AnyAsync(r => r.RequestLogId == requestLogId);
        }

        public async Task<RequestLog?> GetRequestLogAsync(int requestLogId) {
            return await _dbContext.RequestLogs.FirstOrDefaultAsync(r => r.RequestLogId == requestLogId);
        }

        public async Task<IEnumerable<RequestLog>> GetRequestLogsAsync(int page, int limit, string? username = null, string? requestType = null, int? statusCode = null, string? endpoint = null) {
            IEnumerable<RequestLog> logs = await _dbContext.RequestLogs
                .Where(r => (requestType == null || r.RequestType.ToLower() == requestType.ToLower()) &&
                        (statusCode == null || r.StatusCode == statusCode) &&
                        (endpoint == null || r.Endpoint.ToLower() == endpoint.ToLower()))
                .Include(r => r.User).Where(r => (username == null || (r.User != null && r.User.Username.ToLower() == username.ToLower())))
                .Skip((page - 1) * limit).Take(limit).ToListAsync();

            return logs;
        }
    }
}
