using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.DTOs.ProductOption
{
    public class ProductOptionDTO {
        public int ProductOptionId { get; set; }
        public string? Size { get; set; }
        public int? Color { get; set; }
        public double Price { get; set; }
        public double Weight { get; set; }
        public WeightUnits WeightUnit { get; set; }
        public int Inventory { get; set; }
        public int ProductId { get; set; }

        public IEnumerable<string> ProductOptionImageUrls { get; set; }
    }
}
