using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class RequestLog {
        public int RequestLogId { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string Endpoint { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string? RequestBody { get; set; }
        public string RequestHeaders { get; set; } = string.Empty;
        public string? ResponseBody { get; set; }
        public string ResponseHeaders { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public int ProcessingTimeMS { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
