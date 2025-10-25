using SimpleStore.Application.DTOs.ProductOption;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.DTOs.Product
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public int SellerId { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }

        public IEnumerable<ProductTranslationDTO> Translations { get; set; }
        public IEnumerable<ProductOptionDTO> ProductOptions { get; set; }
    }
}
