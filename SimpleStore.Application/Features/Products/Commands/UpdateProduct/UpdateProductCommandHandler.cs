using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Common;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleStore.Core.Constants.Enums;

namespace SimpleStore.Application.Features.Products.Commands.UpdateProduct {
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        public UpdateProductCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Products.DoesProductExistsAsync(request.ProductId)) {
                throw new NotFoundEntityException(nameof(Product), nameof(Product.ProductId), request.ProductId.ToString());
            }

            if (!await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            if (!await _unitOfWork.Categories.DoesCategoryExistsAsync(request.CategoryId)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.CategoryId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductId);
            var existingProduct = await _unitOfWork.Products.GetProductAsync(request.ProductId);

            if (existingProduct == null) {
                throw new LoadingDataFromDatabaseException();
            }

            existingProduct.CategoryId = request.CategoryId;
            existingProduct.BrandId = request.BrandId;

            await _unitOfWork.Products.UpdateProductAsync(existingProduct);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }


        private async Task _ValidatePermissionAsync(int productId) {
            _currentUserService.EnsureHasAnyRole([UserRoles.Seller, UserRoles.Admin]);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();

            int currentUserId = _currentUserService.UserId.Value;

            if (!_currentUserService.IsInRole(UserRoles.Admin)) {
                int? userId = await _unitOfWork.Products.GetUserIdAsync(productId);

                if (userId == null) throw new LoadingDataFromDatabaseException();
                if (userId != currentUserId) throw new ForbiddenAccessException($"Product with id = {productId} is for user with id = {userId} and not with id = {currentUserId}");
            }
        }
    }
}
