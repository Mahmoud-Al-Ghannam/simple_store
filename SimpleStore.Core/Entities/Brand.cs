using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class Brand {
        public int BrandId { get; set; }
        public string? LogoUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public IEnumerable<Product> Products { get; set; }
        public IEnumerable<BrandTranslationDTO> Translations { get; set; }
    }
}
