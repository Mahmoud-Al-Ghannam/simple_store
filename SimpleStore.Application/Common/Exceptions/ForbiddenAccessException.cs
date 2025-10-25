using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common.Exceptions {
    public class ForbiddenAccessException : Exception {
        public ForbiddenAccessException() : base("Access forbidden") { }
        public ForbiddenAccessException(string message) : base($"Access forbidden: {message}") { }
    }
}
