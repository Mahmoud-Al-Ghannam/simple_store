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

namespace SimpleStore.Application.Features.Brands.Commands.AddOrUpdateBrandTranslations {
    internal class AddOrUpdateBrandTranslationsCommandHandler : IRequestHandler<AddOrUpdateBrandTranslationsCommand,Unit> {
        
        private readonly IUnitOfWork _unitOfWork;

        public AddOrUpdateBrandTranslationsCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(AddOrUpdateBrandTranslationsCommand request, CancellationToken cancellationToken) {
            if (! await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            foreach (var translationDTO in request.BrandTranslations) {
                if (!await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(translationDTO.LanguageCode)) {
                    throw new NotFoundEntityException(nameof(Language), nameof(Language.Code), translationDTO.LanguageCode);
                }

                if (await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode,entityType:nameof(Brand),fieldName:nameof(BrandTranslationDTO.Name),fieldValue:translationDTO.Name) && 
                    ! await _unitOfWork.Translations.DoesFieldValueExistsAsync(languageCode: translationDTO.LanguageCode,entityType:nameof(Brand),fieldName:nameof(BrandTranslationDTO.Name),fieldValue:translationDTO.Name, entityId: request.BrandId) 
                    ) {
                    throw new AlreadyExistsEntityForLanguageException(translationDTO.LanguageCode, nameof(Brand), nameof(BrandTranslationDTO.Name), translationDTO.Name);
                }

                await _unitOfWork.Translations.AddOrUpdateTranslationDTOAsync(translationDTO, nameof(Brand), request.BrandId);
            }

            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
