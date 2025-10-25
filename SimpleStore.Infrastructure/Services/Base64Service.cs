using SimpleStore.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Services {
    public class Base64Service : IBase64Service {

        public string ConvertToBase64(byte[] fileBytes) {
            return Convert.ToBase64String(fileBytes);
        }

        public byte[] ConvertFromBase64(string base64String) {
            if (!IsValidBase64(base64String))
                throw new ArgumentException("Invalid base64 string");

            var base64Data = base64String.Contains(",")
                ? base64String.Split(',')[1]
                : base64String;

            return Convert.FromBase64String(base64Data);
        }

        public bool IsValidBase64(string base64String) {
            if (string.IsNullOrWhiteSpace(base64String))
                return false;

            var base64Data = base64String.Contains(",")
                ? base64String.Split(',')[1]
                : base64String;

            if (base64Data.Length % 4 != 0)
                return false;

            return Regex.IsMatch(base64Data, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
        }

        public string GetMimeTypeFromBase64(string base64String) {
            if (!IsValidBase64(base64String) || !base64String.Contains(","))
                return "application/octet-stream";

            var mimeType = base64String.Split(',')[0].Split(':')[1].Split(';')[0];
            return mimeType;
        }

        public string GetFileExtensionFromBase64(string base64String) {
            var mimeType = GetMimeTypeFromBase64(base64String);

            return mimeType switch {
                "image/jpeg" => "jpg",
                "image/png" => "png",
                "image/gif" => "gif",
                "application/pdf" => "pdf",
                "text/plain" => "txt",
                "application/msword" => "doc",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => "docx",
                _ => "bin"
            };
        }

    }
}
