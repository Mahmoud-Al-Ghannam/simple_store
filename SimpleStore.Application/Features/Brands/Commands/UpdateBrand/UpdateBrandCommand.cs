using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.UpdateBrand {
    public class UpdateBrandCommand : IRequest<Unit> {
        public int BrandId { get; set; }
        public string? LogoBase64{ get; set; }
    }
}
