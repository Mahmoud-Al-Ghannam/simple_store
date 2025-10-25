using MediatR;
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

namespace SimpleStore.Application.Features.Products.Commands.AddOrUpdateProductTranslations {
    public class AddOrUpdateProductTranslationsCommandHandler : IRequestHandler<AddOrUpdateProductTranslationsCommand,Unit> {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public AddOrUpdateProductTranslationsCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(AddOrUpdateProductTranslationsCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Products.DoesProductExistsAsync(request.ProductId)) {
                throw new NotFoundEntityException(nameof(Product), nameof(Product.ProductId), request.ProductId.ToString());
            }
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductId);

            foreach (var translationDTO in request.ProductTranslations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Product), fieldName: nameof(ProductTranslationDTO.Name), fieldValue: translationDTO.Name) &&
                    !await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Product), fieldName: nameof(ProductTranslationDTO.Name), fieldValue: translationDTO.Name, entityId: request.ProductId)
                    ) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Product), nameof(ProductTranslationDTO.Name), translationDTO.Name);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Product), fieldName: nameof(ProductTranslationDTO.Description), fieldValue: translationDTO.Description) &&
                    !await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Product), fieldName: nameof(ProductTranslationDTO.Description), fieldValue: translationDTO.Description, entityId: request.ProductId)
                    ) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Product), nameof(ProductTranslationDTO.Description), translationDTO.Description);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Product), request.ProductId);
            }

            await _unitOfWork.CommitTransactionAsync();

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
