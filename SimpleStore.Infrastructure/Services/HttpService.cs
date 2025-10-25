using Microsoft.AspNetCore.Http;
using SimpleStore.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Services {
    public class HttpService : IHttpService {

        private readonly IHttpContextAccessor _contextAccessor;

        public HttpService(IHttpContextAccessor contextAccessor) {
            _contextAccessor = contextAccessor;
        }

        public string GetBaseUrl() {
            HttpRequest? request = _contextAccessor.HttpContext?.Request;
            if (request == null) return string.Empty;
            return $"{request.Scheme}://{request.Host}";
        }

        public string? WrapPathWithBaseUrl(string? path) {
            if (path == null) return null;
            path = path.Replace("//", "/");
            path = path.Replace("\\", "/");
            return $"{GetBaseUrl()}/{path}";
        }
    }
}
