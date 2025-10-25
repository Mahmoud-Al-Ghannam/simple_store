using MediatR;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.AddBrand {
    public class AddBrandCommandHandler : IRequestHandler<AddBrandCommand, int> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _webEnvironment;
        private readonly IBase64Service _base64Service;

        public AddBrandCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, IBase64Service base64Service, IWebHostEnvironment webEnvironment) {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _base64Service = base64Service;
            _webEnvironment = webEnvironment;
        }

        public async Task<int> Handle(AddBrandCommand request, CancellationToken cancellationToken) {
            string? logoUrl = null;

            if (request.LogoBase64 != null) {
                string extension = _base64Service.GetFileExtensionFromBase64(request.LogoBase64);

                if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                    throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ",AppConstants.FileSettings.AllowedImageExtensions)}");
                }

                string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
                logoUrl = Path.Combine(RootPaths.BrandLogosPath, filename);
                string fullPath = Path.Combine(_webEnvironment.WebRootPath, RootPaths.BrandLogosPath);
                await _fileService.SaveFileAsync(request.LogoBase64, fullPath, filename);
            }


            Brand brand = new Brand() {
                LogoUrl = logoUrl,
            };

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Brands.AddBrandAsync(brand);
            await _unitOfWork.SaveChangesAsync();

            foreach (var translationDTO in request.Translations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Brand), fieldName: nameof(BrandTranslationDTO.Name), fieldValue: translationDTO.Name)) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Brand), nameof(BrandTranslationDTO.Name), translationDTO.Name);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Brand), brand.BrandId);
            }

            await _unitOfWork.CommitTransactionAsync();
            return brand.BrandId;
        }
    }
}
