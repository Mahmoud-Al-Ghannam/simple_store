using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.DeleteProduct {
    public class DeleteProductCommand : IRequest<Unit> {
        public int ProductId { get; set; }
    }
}
