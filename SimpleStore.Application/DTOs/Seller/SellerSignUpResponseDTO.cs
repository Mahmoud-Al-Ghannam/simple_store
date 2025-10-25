using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.DTOs.Seller
{
    public class SellerSignUpResponseDTO
    {
        public int SellerId { get; set; }
        public string JwtToken { get; set; }
    }
}
