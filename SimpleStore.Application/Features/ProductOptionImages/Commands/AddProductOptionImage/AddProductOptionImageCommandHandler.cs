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
using Azure.Core;

namespace SimpleStore.Application.Features.ProductOptionImages.Commands.AddProductOptionImage {
    internal class AddProductOptionImageCommandHandler : IRequestHandler<AddProductOptionImageCommand, int> {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IBase64Service _base64Service;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUserService _currentUserService;

        public AddProductOptionImageCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, IWebHostEnvironment webHostEnvironment, IBase64Service base64Service, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _webHostEnvironment = webHostEnvironment;
            _base64Service = base64Service;
            _currentUserService = currentUserService;
        }

        public async Task<int> Handle(AddProductOptionImageCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.ProductOptions.DoesProductOptionExistsAsync(request.ProductOptionId)) {
                throw new NotFoundEntityException(nameof(ProductOption), nameof(ProductOption.ProductOptionId), request.ProductOptionId.ToString());
            }

            int logoSizeBytes = request.ImageBase64 == null ? 0 : _base64Service.ConvertFromBase64(request.ImageBase64).Length;
            if (logoSizeBytes > AppConstants.FileSettings.MaxImageFileSizeBytes) {
                throw new BadRequestException($"The image size must be {AppConstants.FileSettings.MaxImageFileSizeBytes} bytes or fewer");
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductOptionId);

            string extension = _base64Service.GetFileExtensionFromBase64(request.ImageBase64);

            if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ", AppConstants.FileSettings.AllowedImageExtensions)}");
            }
            string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
            string Url = Path.Combine(RootPaths.ProductImagesPath, filename);
            string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, RootPaths.ProductImagesPath);
            await _fileService.SaveFileAsync(request.ImageBase64, fullPath, filename);

            ProductOptionImage productOptionImage = new ProductOptionImage {
                ProductOptionId = request.ProductOptionId,
                Url = Url
            };


            await _unitOfWork.ProductOptionImages.AddImageAsync(productOptionImage);
            await _unitOfWork.CommitTransactionAsync();
            return productOptionImage.ProductOptionImageId;
        }
    

        private async Task _ValidatePermissionAsync (int productOptionId) {
            _currentUserService.EnsureInRole(UserRoles.Seller);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();

            int currentUserId = _currentUserService.UserId.Value;
            int? userId = await _unitOfWork.ProductOptions.GetUserIdAsync(productOptionId);

            if (userId == null) throw new LoadingDataFromDatabaseException();
            if (userId != currentUserId) throw new ForbiddenAccessException($"Product option with id = {productOptionId} is for user with id = {userId} and not with id = {currentUserId}");
        }
    }
}
