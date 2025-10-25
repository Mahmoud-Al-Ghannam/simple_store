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

namespace SimpleStore.Application.Features.ProductOptions.Commands.DeleteProductOption {
    public class DeleteProductOptionCommandHandler : IRequestHandler<DeleteProductOptionCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUserService _currentUserService;
        public DeleteProductOptionCommandHandler(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(DeleteProductOptionCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.ProductOptions.DoesProductOptionExistsAsync(request.ProductOptionId)) {
                throw new NotFoundEntityException(nameof(ProductOption), nameof(ProductOption.ProductOptionId), request.ProductOptionId.ToString());
            }

            var productOption = await _unitOfWork.ProductOptions.GetProductOptionAsync(request.ProductOptionId);
            if (productOption == null) throw new LoadingDataFromDatabaseException();

            List<string> imageUrls = productOption.ProductOptionImages?.Select(i => i.Url).ToList() ?? [];
            imageUrls = imageUrls.Select(url => Path.Combine(_webHostEnvironment.WebRootPath, url)).ToList();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductOptionId);

            int optionsCount = await _unitOfWork.Products.GetProductOptionsCountAsync(productOption.ProductId);

            if (optionsCount == 1) {
                throw new BadRequestException($"The product with id = {productOption.ProductId} has only one product option and you can't delete it");
            }

            await _unitOfWork.ProductOptions.DeleteProductOptionAsync(request.ProductOptionId);
            await _unitOfWork.CommitTransactionAsync();

            foreach (var imageUrl in imageUrls) {
                if (File.Exists(imageUrl)) {
                    File.Delete(imageUrl);
                }
            }

            return Unit.Value;
        }

        private async Task _ValidatePermissionAsync(int productOptionId) {
            _currentUserService.EnsureHasAnyRole([UserRoles.Seller, UserRoles.Admin]);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();
            int currentUserId = _currentUserService.UserId.Value;

            if (!_currentUserService.IsInRole(UserRoles.Admin)) {
                int? userId = await _unitOfWork.ProductOptions.GetUserIdAsync(productOptionId);

                if (userId == null) throw new LoadingDataFromDatabaseException();
                if (userId != currentUserId) throw new ForbiddenAccessException($"Product option with id = {productOptionId} is for user with id = {userId} and not with id = {currentUserId}");
            }
        }
    }
}
