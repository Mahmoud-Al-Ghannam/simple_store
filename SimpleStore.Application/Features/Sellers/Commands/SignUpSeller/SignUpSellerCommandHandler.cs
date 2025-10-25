using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs.Seller;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Sellers.Commands.SignUpSeller
{
    public class SignUpSellerCommandHandler : IRequestHandler<SignUpSellerCommand, SellerSignUpResponseDTO> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IBase64Service _base64Service;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SignUpSellerCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, ITokenService tokenService, IBase64Service base64Service, IWebHostEnvironment webHostEnvironment) {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _tokenService = tokenService;
            _base64Service = base64Service;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<SellerSignUpResponseDTO> Handle(SignUpSellerCommand request, CancellationToken cancellationToken) {
            if (await _unitOfWork.Users.DoesUserExistsByUsernameAsync(request.Username)) { 
                throw new AlreadyExistsEntityException(nameof(Seller),nameof(User.Username), request.Username);
            }

            if (request.LanguageCode != null && !await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(request.LanguageCode)) {
                throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), request.LanguageCode);
            }

            int logoSizeBytes = request.ImageBase64 == null ? 0 : _base64Service.ConvertFromBase64(request.ImageBase64).Length;
            if (logoSizeBytes > AppConstants.FileSettings.MaxImageFileSizeBytes) {
                throw new BadRequestException($"The image size must be {AppConstants.FileSettings.MaxImageFileSizeBytes} bytes or fewer");
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            PasswordHasher<object> passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword(null, request.Password);

            string? imageUrl = null;
            if (request.ImageBase64 != null) {
                string extension = _base64Service.GetFileExtensionFromBase64(request.ImageBase64);

                if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                    throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ", AppConstants.FileSettings.AllowedImageExtensions)}");
                }
                string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
                imageUrl = Path.Combine(RootPaths.UserImagesPath, filename);
                string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, RootPaths.UserImagesPath); 
                await _fileService.SaveFileAsync(request.ImageBase64, fullPath, filename);
            }

            int? langId = null;
            if (request.LanguageCode != null) {
                langId = (await _unitOfWork.Languages.GetLanguageByCodeAsync(request.LanguageCode))?.LanguageId;
            }

            Seller seller = new Seller() {
                User = new User() {
                    Username = request.Username,
                    HashPassword = hashedPassword,
                    Email = request.Email,
                    ImageUrl = imageUrl,
                    LanguageId = langId
                }
            };

            await _unitOfWork.Sellers.AddSellerAsync(seller);
            await _unitOfWork.CommitTransactionAsync();
            
            string jwt = _tokenService.GenerateJwtToken(seller.User, [UserRoles.Seller]);
            return new SellerSignUpResponseDTO { 
                SellerId = seller.SellerId,
                JwtToken = jwt,
            };
        }
    }
}
