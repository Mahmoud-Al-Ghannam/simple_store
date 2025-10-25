using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Interfaces {
    public interface IBase64Service {
        public string ConvertToBase64(byte[] fileBytes);
        public byte[] ConvertFromBase64(string base64String);
        bool IsValidBase64(string base64String);
        string GetMimeTypeFromBase64(string base64String);
        string GetFileExtensionFromBase64(string base64String);

    }
}
