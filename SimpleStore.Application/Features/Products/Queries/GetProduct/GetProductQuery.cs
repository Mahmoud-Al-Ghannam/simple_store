using MediatR;
using SimpleStore.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Queries.GetProduct
{
    public class GetProductQuery : IRequest <ProductDTO>{
        public int ProductId { get; set; }
        public bool WithDetails { get; set; }
    }
}
