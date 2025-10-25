using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Application.DTOs.Product;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Queries.GetProducts {
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IEnumerable<ShortProductDTO>> {
        
        private readonly IUnitOfWork _unitOfWork;
        
        public GetProductsQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ShortProductDTO>> Handle(GetProductsQuery request, CancellationToken cancellationToken) {
            var products = await _unitOfWork.Products.GetProductsAsync(request.Page, request.Limit);
            return products.Select(product => new ShortProductDTO {
                ProductId = product.ProductId,
                BrandId = product.BrandId,
                CategoryId = product.CategoryId,
                SellerId = product.SellerId,
                Translations = product.Translations
            });
        }
    }
}
