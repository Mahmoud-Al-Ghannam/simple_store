using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Common;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleStore.Core.Constants.Enums;

namespace SimpleStore.Application.Features.ProductOptions.Commands.AddProductOption {
    public class AddProductOptionCommandHandler : IRequestHandler<AddProductOptionCommand, int> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBase64Service _base64Service;
        private readonly ICurrentUserService _currentUserService;

        public AddProductOptionCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, IWebHostEnvironment webHostEnvironment, IBase64Service base64Service, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _webHostEnvironment = webHostEnvironment;
            _base64Service = base64Service;
            _currentUserService = currentUserService;
        }

        public async Task<int> Handle(AddProductOptionCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Products.DoesProductExistsAsync(request.ProductId)) {
                throw new NotFoundEntityException(nameof(Product), nameof(Product.ProductId), request.ProductId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductId);
            
            ProductOption productOption = new ProductOption {
                ProductId = request.ProductId,
                Color = request.Color,
                Inventory = request.Inventory,
                Price = request.Price,
                Size = request.Size,
                Weight = request.Weight,
                WeightUnit = request.WeightUnit,
                ProductOptionImages = (
                    await Task.WhenAll(request.ImagesBase64.Select(async imgBase64 => {

                        int logoSizeBytes = imgBase64 == null ? 0 : _base64Service.ConvertFromBase64(imgBase64).Length;
                        if (logoSizeBytes > AppConstants.FileSettings.MaxImageFileSizeBytes) {
                            throw new BadRequestException($"The image size must be {AppConstants.FileSettings.MaxImageFileSizeBytes} bytes or fewer");
                        }

                        string extension = _base64Service.GetFileExtensionFromBase64(imgBase64);

                        if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                            throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ", AppConstants.FileSettings.AllowedImageExtensions)}");
                        }
                        string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
                        string Url = Path.Combine(RootPaths.ProductImagesPath, filename);
                        string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, RootPaths.ProductImagesPath);
                        await _fileService.SaveFileAsync(imgBase64, fullPath, filename);
                        return new ProductOptionImage {
                            Url = Url
                        };
                    }))
                ).ToList()
            };


            await _unitOfWork.ProductOptions.AddProductOptionAsync(productOption);
            await _unitOfWork.CommitTransactionAsync();
            return productOption.ProductOptionId;
        }


        private async Task _ValidatePermissionAsync(int productId) {
            _currentUserService.EnsureInRole(UserRoles.Seller);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();

            int currentUserId = _currentUserService.UserId.Value;
            int? userId = await _unitOfWork.Products.GetUserIdAsync(productId);

            if (userId == null) throw new LoadingDataFromDatabaseException();
            if (userId != currentUserId) throw new ForbiddenAccessException($"Product with id = {productId} is for user with id = {userId} and not with id = {currentUserId}");
        }
    }
}
