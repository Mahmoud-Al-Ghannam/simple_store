using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SimpleStore.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Services {
    public class FileService : IFileService {
        
        private readonly IBase64Service _base64Service;

        public FileService(IBase64Service base64Service) {
            _base64Service = base64Service;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderPath) {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            byte[] bytes =  ms.ToArray();

            return await SaveFileAsync(bytes,folderPath, file.FileName);
        }

        public async Task<string> SaveFileAsync(byte[] fileBytes, string folderPath,string filename) {
            string fullPath = Path.Combine(folderPath,filename);
            await File.WriteAllBytesAsync(fullPath,fileBytes);
            return fullPath;
        }

        public async Task<string> SaveFileAsync(string fileBase64, string folderPath, string filename) {
            return await SaveFileAsync(_base64Service.ConvertFromBase64(fileBase64),folderPath,filename);
        }
    }
}
