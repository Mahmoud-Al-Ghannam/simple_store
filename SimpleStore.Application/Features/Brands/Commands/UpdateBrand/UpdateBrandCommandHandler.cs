using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.UpdateBrand {
    public class UpdateBrandCommandHandler : IRequestHandler<UpdateBrandCommand, Unit> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IBase64Service _base64Service;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public UpdateBrandCommandHandler(IFileService fileService, IUnitOfWork unitOfWork, IBase64Service base64Service, IWebHostEnvironment webHostEnvironment) {
            _fileService = fileService;
            _unitOfWork = unitOfWork;
            _base64Service = base64Service;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<Unit> Handle(UpdateBrandCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            int logoSizeBytes = request.LogoBase64 == null ? 0 : _base64Service.ConvertFromBase64(request.LogoBase64).Length;
            if (logoSizeBytes > AppConstants.FileSettings.MaxImageFileSizeBytes) {
                throw new BadRequestException($"The logo size must be {AppConstants.FileSettings.MaxImageFileSizeBytes} bytes or fewer");
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var existingBrand = await _unitOfWork.Brands.GetBrandAsync(request.BrandId);

            if (existingBrand == null) {
                throw new LoadingDataFromDatabaseException();
            }

            string? oldImageUrl = null;
            if (existingBrand.LogoUrl != null)
                oldImageUrl = Path.Combine(_webHostEnvironment.WebRootPath, existingBrand.LogoUrl);

            string? newLogoUrl = null;
            if (request.LogoBase64 != null) {
                string extension = _base64Service.GetFileExtensionFromBase64(request.LogoBase64);

                if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                    throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ", AppConstants.FileSettings.AllowedImageExtensions)}");
                }
                string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
                newLogoUrl = Path.Combine(RootPaths.BrandLogosPath, filename);
                string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, RootPaths.BrandLogosPath);
                await _fileService.SaveFileAsync(request.LogoBase64, fullPath, filename);
            }

            existingBrand.LogoUrl = newLogoUrl;

            await _unitOfWork.Brands.UpdateBrandAsync(existingBrand);
            await _unitOfWork.CommitTransactionAsync();

            if (File.Exists(oldImageUrl)) {
                File.Delete(oldImageUrl);
            }

            return Unit.Value;
        }
    }
}
