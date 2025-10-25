using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class User {
        public int UserId { get; set; }
        public string HashPassword { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? LanguageId { get; set; }
        public Language? Language { get; set; }
        public bool IsAdmin { get; set; }
    }
}
