using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.DTOs.TranslationDTOs {
    public class ProductTranslationDTO : TranslationDTO {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
    }
}
