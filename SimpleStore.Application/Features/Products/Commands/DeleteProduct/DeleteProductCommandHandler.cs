using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.DeleteProduct {
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand,Unit> {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUserService _currentUserService;

        public DeleteProductCommandHandler(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Products.DoesProductExistsAsync(request.ProductId)) {
                throw new NotFoundEntityException(nameof(Product), nameof(Product.ProductId), request.ProductId.ToString());
            }

            var product = await _unitOfWork.Products.GetProductAsync(request.ProductId, true);
            if (product == null) throw new LoadingDataFromDatabaseException();

            List<string> imageUrls = product.ProductOptions?.SelectMany(o => o.ProductOptionImages?.Select(i => i.Url) ?? []).ToList() ?? [];
            imageUrls = imageUrls.Select (url => Path.Combine(_webHostEnvironment.WebRootPath, url)).ToList();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductId);
            await _unitOfWork.Products.DeleteProductAsync(request.ProductId);
            await _unitOfWork.Translations.DeleteAllTranslationsForEntityAsync(nameof(Product), request.ProductId);
            await _unitOfWork.CommitTransactionAsync();

            foreach (var imageUrl in imageUrls) {
                if (File.Exists(imageUrl)) {
                    File.Delete(imageUrl);
                }
            }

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
