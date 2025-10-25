using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptionImages.Commands.DeleteProductOptionImage {
    public class DeleteProductOptionImageCommand : IRequest<Unit> {
        public int ProductOptionImageId { get; set; }
    }
}
