using MediatR;
using Microsoft.AspNetCore.Hosting;
using SimpleStore.Application.Common;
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

namespace SimpleStore.Application.Features.Users.Commands.UpdateUser {
    public class UpdateCurrentUserCommandHandler : IRequestHandler<UpdateCurrentUserCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IBase64Service _base64Service;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileService _fileService;
        private readonly ICurrentUserService _currentUserService;

        public UpdateCurrentUserCommandHandler(IFileService fileService, IUnitOfWork unitOfWork, IBase64Service base64Service, IWebHostEnvironment webHostEnvironment, ICurrentUserService currentUserService) {
            _fileService = fileService;
            _unitOfWork = unitOfWork;
            _base64Service = base64Service;
            _webHostEnvironment = webHostEnvironment;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken) {
            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();
            int currentUserId = _currentUserService.UserId.Value;


            int logoSizeBytes = request.ImageBase64 == null ? 0 : _base64Service.ConvertFromBase64(request.ImageBase64).Length;
            if (logoSizeBytes > AppConstants.FileSettings.MaxImageFileSizeBytes) {
                throw new BadRequestException($"The image size must be {AppConstants.FileSettings.MaxImageFileSizeBytes} bytes or fewer");
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            User? currentUser = await _unitOfWork.Users.GetUserAsync(currentUserId);
            if (currentUser == null) throw new UnauthorizedAccessException();

            if (request.LanguageCode != null && !await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(request.LanguageCode)) {
                throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), request.LanguageCode.ToString());
            }

            currentUser.Email = request.Email;

            int? langId = null;
            if (request.LanguageCode != null) {
                langId = (await _unitOfWork.Languages.GetLanguageByCodeAsync(request.LanguageCode))?.LanguageId;
                if (langId == null)
                    throw new LoadingDataFromDatabaseException();
            }
            currentUser.LanguageId = langId;

            string? oldImageUrl = null;
            if (currentUser.ImageUrl != null) {
                oldImageUrl = Path.Combine(_webHostEnvironment.WebRootPath, currentUser.ImageUrl);
            }


            string? newImageUrl = null;
            if (request.ImageBase64 != null) {
                string extension = _base64Service.GetFileExtensionFromBase64(request.ImageBase64);

                if (!AppConstants.FileSettings.AllowedImageExtensions.Contains(extension)) {
                    throw new BadRequestException($"The extension ({extension}) of image must to be one of these: {string.Join(", ", AppConstants.FileSettings.AllowedImageExtensions)}");
                }
                string filename = $"{Guid.NewGuid().ToString()}_file.{extension}";
                newImageUrl = Path.Combine(RootPaths.UserImagesPath, filename);
                string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, RootPaths.UserImagesPath);
                await _fileService.SaveFileAsync(request.ImageBase64, fullPath, filename);
            }
            currentUser.ImageUrl = newImageUrl;

            await _unitOfWork.Users.UpdateUserAsync(currentUser);
            await _unitOfWork.CommitTransactionAsync();

            if (File.Exists(oldImageUrl)) {
                File.Delete(oldImageUrl);
            }


            return Unit.Value;
        }

    }
}
