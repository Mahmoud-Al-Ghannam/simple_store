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
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptionImages.Commands.DeleteProductOptionImage {
    public class DeleteProductOptionImageCommandHandler : IRequestHandler<DeleteProductOptionImageCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUserService _currentUserService;

        public DeleteProductOptionImageCommandHandler(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(DeleteProductOptionImageCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.ProductOptionImages.DoesImageExistsAsync(request.ProductOptionImageId)) {
                throw new NotFoundEntityException(nameof(ProductOptionImage), nameof(ProductOptionImage.ProductOptionImageId), request.ProductOptionImageId.ToString());
            }

            ProductOptionImage? existingImage = await _unitOfWork.ProductOptionImages.GetImageAsync(request.ProductOptionImageId);
            if (existingImage == null) {
                throw new LoadingDataFromDatabaseException();
            }

            string url = Path.Combine(_webHostEnvironment.WebRootPath, existingImage.Url);

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductOptionImageId);

            await _unitOfWork.ProductOptionImages.DeleteImageAsync(request.ProductOptionImageId);
            await _unitOfWork.CommitTransactionAsync();

            if (File.Exists(url)) {
                File.Delete(url);
            }


            return Unit.Value;
        }


        private async Task _ValidatePermissionAsync(int productOptionImageId) {
            _currentUserService.EnsureHasAnyRole([UserRoles.Seller, UserRoles.Admin]);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();
            int currentUserId = _currentUserService.UserId.Value;

            if (!_currentUserService.IsInRole(UserRoles.Admin)) {
                int? userId = await _unitOfWork.ProductOptionImages.GetUserIdAsync(productOptionImageId);

                if (userId == null) throw new LoadingDataFromDatabaseException();
                if (userId != currentUserId) throw new ForbiddenAccessException($"Product option image with id = {productOptionImageId} is for user with id = {userId} and not with id = {currentUserId}");
            }
        }
    }
}
