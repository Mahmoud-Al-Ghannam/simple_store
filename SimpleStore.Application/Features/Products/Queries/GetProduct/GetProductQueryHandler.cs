using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs.Product;
using SimpleStore.Application.DTOs.ProductOption;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Queries.GetProduct
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDTO> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpService _httpService;

        public GetProductQueryHandler(IUnitOfWork unitOfWork, IHttpService httpService) {
            _unitOfWork = unitOfWork;
            _httpService = httpService;
        }

        public async Task<ProductDTO> Handle(GetProductQuery request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Products.DoesProductExistsAsync(request.ProductId)) {
                throw new NotFoundEntityException(nameof(Product), nameof(Product.ProductId), request.ProductId.ToString());
            }

            var product = await _unitOfWork.Products.GetProductAsync(request.ProductId,request.WithDetails);
            if (product == null) throw new LoadingDataFromDatabaseException();

            var productDTO = new ProductDTO() {
                ProductId = product.ProductId,
                BrandId = product.BrandId,
                SellerId = product.SellerId,
                CategoryId = product.CategoryId,
                ProductOptions = product.ProductOptions?.Select(o => new ProductOptionDTO { 
                    ProductOptionId = o.ProductOptionId,
                    Color = o.Color,
                    Inventory = o.Inventory,
                    Price = o.Price,
                    ProductId = o.ProductId,
                    Size = o.Size,
                    Weight = o.Weight,
                    WeightUnit = o.WeightUnit,
                    ProductOptionImageUrls = o.ProductOptionImages?.Select(i => _httpService.WrapPathWithBaseUrl(i.Url)) ?? []
                }) ?? [],
                Translations = await _unitOfWork.Translations.GetTranslationsForEntityAsync<ProductTranslationDTO>(nameof(Product), request.ProductId)
            };

            return productDTO;
        }
    }
}
