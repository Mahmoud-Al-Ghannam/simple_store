using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Entities {
    public class Seller {
        public int SellerId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public IEnumerable<Product> Products { get; set; }
    }
}
