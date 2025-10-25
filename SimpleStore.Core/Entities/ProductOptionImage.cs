using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class ProductOptionImage {
        public int ProductOptionImageId { get; set; }   
        public string Url { get; set; }

        public int ProductOptionId { get; set; }
        public ProductOption ProductOption { get; set; }
    }
}
