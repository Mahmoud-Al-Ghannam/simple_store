using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptionImages.Commands.AddProductOptionImage {
    public class AddProductOptionImageCommand : IRequest <int> {
        public int ProductOptionId { get; set; }
        public string ImageBase64 { get; set; }
    }
}
