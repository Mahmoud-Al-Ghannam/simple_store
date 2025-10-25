using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Interfaces {
    public interface IFileService {
        public Task<string> SaveFileAsync(IFormFile file,string folderPath);
        public Task<string> SaveFileAsync(byte[] fileBytes,string folderPath,string filename);
        public Task<string> SaveFileAsync(string fileBase64,string folderPath,string filename);
    }
}
