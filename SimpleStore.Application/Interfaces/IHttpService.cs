using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Interfaces {
    public interface IHttpService {
        public string GetBaseUrl();
        public string? WrapPathWithBaseUrl(string? path);
    }
}
