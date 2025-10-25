using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.DeleteBrand {
    public class DeleteBrandCommand : IRequest<Unit> {
        public int BrandId { get; set; }    
    }
}
