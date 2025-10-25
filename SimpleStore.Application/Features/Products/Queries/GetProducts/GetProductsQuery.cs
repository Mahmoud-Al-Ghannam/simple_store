using MediatR;
using SimpleStore.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Queries.GetProducts {
    public class GetProductsQuery : IRequest <IEnumerable<ShortProductDTO>>{
        public int Page {  get; set; }
        public int Limit { get; set; }
    }
}
