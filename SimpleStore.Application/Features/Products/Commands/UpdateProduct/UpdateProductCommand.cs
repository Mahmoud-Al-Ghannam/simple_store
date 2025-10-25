using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.UpdateProduct {
    public class UpdateProductCommand : IRequest<Unit> {
        public int ProductId { get; set; }
        public int CategoryId { get; set; } 
        public int BrandId { get; set; } 
    }
}
