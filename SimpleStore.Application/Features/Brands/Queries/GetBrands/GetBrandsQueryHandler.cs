using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Queries.GetBrands {
    public class GetBrandsQueryHandler : IRequestHandler<GetBrandsQuery, IEnumerable<BrandDTO>> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpService _httpService;

        public GetBrandsQueryHandler(IUnitOfWork unitOfWork, IHttpService httpService) {
            _unitOfWork = unitOfWork;
            _httpService = httpService;
        }

        public async Task<IEnumerable<BrandDTO>> Handle(GetBrandsQuery request, CancellationToken cancellationToken) {
            var brands = await _unitOfWork.Brands.GetBrandsAsync(request.Page, request.Limit);
            string baseUrl = _httpService.GetBaseUrl();
            return brands.Select(brand => new BrandDTO {
                BrandId = brand.BrandId,
                CreatedAt = brand.CreatedAt,
                LogoUrl = _httpService.WrapPathWithBaseUrl(brand.LogoUrl),
                Translations = brand.Translations,
            });
        }
    }
}
