using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class Category {
        public int CategoryId { get; set; }
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public IEnumerable<Product> Products { get; set; }

        public IEnumerable<CategoryTranslationDTO> Translations { get; set; }
    }
}
