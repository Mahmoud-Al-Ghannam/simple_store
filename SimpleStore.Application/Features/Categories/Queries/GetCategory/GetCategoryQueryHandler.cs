using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Queries.GetCategory {
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, CategoryDTO> {

        private readonly IUnitOfWork _unitOfWork;

        public GetCategoryQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryDTO> Handle(GetCategoryQuery request, CancellationToken cancellationToken) {
            if (! await _unitOfWork.Categories.DoesCategoryExistsAsync(request.CategoryId)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.CategoryId.ToString());
            }

            var category = await _unitOfWork.Categories.GetCategoryAsync(request.CategoryId);
            if (category == null) throw new LoadingDataFromDatabaseException();

            var categoryDTO = new CategoryDTO() { 
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Translations = await _unitOfWork.Translations.GetTranslationsForEntityAsync<CategoryTranslationDTO>(nameof(Category), request.CategoryId)
            };

            return categoryDTO;
        }
    }
}
