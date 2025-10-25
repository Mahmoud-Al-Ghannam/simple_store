using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Queries.GetBrand {
    public class GetBrandQuery : IRequest<BrandDTO>{
        public int BrandId { get; set; }    
    }
}
