using MediatR;
using SimpleStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Queries.GetBrands {
    public class GetBrandsQuery : IRequest<IEnumerable<BrandDTO>>{
        public int Page { get; set; }
        public int Limit { get; set; }
    }
}
