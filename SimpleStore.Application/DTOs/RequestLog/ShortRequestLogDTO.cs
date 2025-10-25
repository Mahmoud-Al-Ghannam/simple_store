using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.DTOs.RequestLog {
    public class ShortRequestLogDTO {
        public int RequestLogId { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string Endpoint { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public int ProcessingTimeMS { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
