using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class Product {
        public int ProductId { get; set; }

        public int SellerId { get; set; }
        public Seller Seller { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public IEnumerable<ProductTranslationDTO> Translations { get; set; }
        public IEnumerable<ProductOption> ProductOptions { get; set; }
    }
}
