using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Queries.GetBrand {
    internal class GetBrandQueryHandler : IRequestHandler<GetBrandQuery, BrandDTO> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpService _httpService;

        public GetBrandQueryHandler(IUnitOfWork unitOfWork, IHttpService httpService) {
            _unitOfWork = unitOfWork;
            _httpService = httpService;
        }

        public async Task<BrandDTO> Handle(GetBrandQuery request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            var brand = await _unitOfWork.Brands.GetBrandAsync(request.BrandId);
            if (brand == null) throw new LoadingDataFromDatabaseException();

            var brandDTO = new BrandDTO() {
                BrandId = brand.BrandId,
                LogoUrl = brand.LogoUrl == null ? null : Path.Combine(_httpService.GetBaseUrl(),brand.LogoUrl),
                CreatedAt = brand.CreatedAt,
                Translations = await _unitOfWork.Translations.GetTranslationsForEntityAsync<BrandTranslationDTO>(nameof(Brand), request.BrandId)
            };

            return brandDTO;
        }
    }
}
