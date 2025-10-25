using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.DTOs {
    public class CategoryDTO {
        public int CategoryId { get; set; }
        public int? ParentCategoryId { get; set; }

        public IEnumerable<CategoryTranslationDTO> Translations { get; set; }   
    }
}
