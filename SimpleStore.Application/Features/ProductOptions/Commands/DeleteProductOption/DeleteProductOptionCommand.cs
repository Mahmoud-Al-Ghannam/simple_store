using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptions.Commands.DeleteProductOption {
    public class DeleteProductOptionCommand : IRequest<Unit> {
        public int ProductOptionId { get; set; }
    }
}
