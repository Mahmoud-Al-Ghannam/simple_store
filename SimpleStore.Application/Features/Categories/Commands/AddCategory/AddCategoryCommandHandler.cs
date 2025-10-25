using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddCategory {
    internal class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommand, int> {
        
        private readonly IUnitOfWork _unitOfWork;

        public AddCategoryCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(AddCategoryCommand request, CancellationToken cancellationToken) {
            if (request.ParentCategoryId != null && !await _unitOfWork.Categories.DoesCategoryExistsAsync(request.ParentCategoryId.Value)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.ParentCategoryId.Value.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            Category category = new Category() { 
                ParentCategoryId = request.ParentCategoryId,
            };

            await _unitOfWork.Categories.AddCategoryAsync(category);
            await _unitOfWork.SaveChangesAsync();

            foreach (var translationDTO in request.Translations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode, entityType: nameof(Category), fieldName: nameof(CategoryTranslationDTO.Name), fieldValue: translationDTO.Name)) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Category), nameof(CategoryTranslationDTO.Name), translationDTO.Name);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Category), category.CategoryId);
            }
            await _unitOfWork.CommitTransactionAsync();
            return category.CategoryId;
        }
    }
}
