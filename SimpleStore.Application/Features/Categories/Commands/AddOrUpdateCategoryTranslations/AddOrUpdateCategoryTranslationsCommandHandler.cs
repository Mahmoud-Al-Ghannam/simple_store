using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddOrUpdateCategoryTranslations {
    public class AddOrUpdateCategoryTranslationsCommandHandler : IRequestHandler<AddOrUpdateCategoryTranslationsCommand,Unit> {
        private readonly IUnitOfWork _unitOfWork;

        public AddOrUpdateCategoryTranslationsCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(AddOrUpdateCategoryTranslationsCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Categories.DoesCategoryExistsAsync(request.CategoryId)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.CategoryId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            foreach (var translationDTO in request.CategoryTranslations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Category), fieldName: nameof(CategoryTranslationDTO.Name), fieldValue: translationDTO.Name) &&
                    !await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Category), fieldName: nameof(CategoryTranslationDTO.Name), fieldValue: translationDTO.Name, entityId: request.CategoryId)
                    ) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Category), nameof(CategoryTranslationDTO.Name), translationDTO.Name);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Category), request.CategoryId);
            }

            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
