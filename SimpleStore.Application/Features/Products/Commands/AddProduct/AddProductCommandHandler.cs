using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.AddProduct {
    internal class AddProductCommandHandler : IRequestHandler<AddProductCommand, int> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IBase64Service _base64Service;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUserService _currentUserService;

        public AddProductCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, IBase64Service base64Service, IWebHostEnvironment webHostEnvironment, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _base64Service = base64Service;
            _webHostEnvironment = webHostEnvironment;
            _currentUserService = currentUserService;
        }

        public async Task<int> Handle(AddProductCommand request, CancellationToken cancellationToken) {
            _currentUserService.EnsureInRole(UserRoles.Seller);
            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();
            int currentUserId = _currentUserService.UserId.Value;

            Seller? currentSeller = await _unitOfWork.Sellers.GetSellerByUserIdAsync(currentUserId);
            if (currentSeller == null) throw new UnauthorizedAccessException();


            if (!await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            if (!await _unitOfWork.Categories.DoesCategoryExistsAsync(request.CategoryId)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.CategoryId.ToString());

            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            Product product = new Product {
                BrandId = request.BrandId,
                CategoryId = request.CategoryId,
                SellerId = currentSeller.SellerId,
                ProductOptions = (await Task.WhenAll(request.ProductOptions.Select(async o => {

                    return new ProductOption {
                        Color = o.Color,
                        Size = o.Size,
                        Price = o.Price,
                        Inventory = o.Inventory,
                        Weight = o.Weight,
                        WeightUnit = o.WeightUnit,
                        ProductOptionImages = (await Task.WhenAll(o.ImagesBase64.Select(async imgBase64 => {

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
                        }))).ToList(),
                    };
                }))).ToList()
            };
            await _unitOfWork.Products.AddProductAsync(product);
            await _unitOfWork.SaveChangesAsync();

            foreach (var translationDTO in request.Translations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Product), fieldName: nameof(ProductTranslationDTO.Name), fieldValue: translationDTO.Name)) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Product), nameof(ProductTranslationDTO.Name), translationDTO.Name);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Product), product.ProductId);
            }

            await _unitOfWork.CommitTransactionAsync();
            return product.ProductId;
        }
    }
}
