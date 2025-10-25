using MediatR;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Enums;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Commands.UpdateLanguage {
    public class UpdateLanguageCommandHandler : IRequestHandler<UpdateLanguageCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;

        public UpdateLanguageCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(UpdateLanguageCommand request, CancellationToken cancellationToken) {
            var languages = await _unitOfWork.Languages.GetLanguagesAsync();
            if (!languages.Any(l => l.LanguageId == request.LanguageId)) {
                throw new NotFoundEntityException(nameof(Language), nameof(Language.LanguageId), request.LanguageId.ToString());
            }
            if (languages.Any(l => l.LanguageId != request.LanguageId && l.Code.ToLower() == request.LanguageCode.ToLower())) {
                throw new AlreadyExistsEntityException(nameof(Language), nameof(Language.Code), request.LanguageCode.ToString());
            }
            if (languages.Any(l => l.LanguageId != request.LanguageId && l.Name.ToLower() == request.LanguageName.ToLower())) {
                throw new AlreadyExistsEntityException(nameof(Language), nameof(Language.Name), request.LanguageName.ToString());
            }

            Language existingLang = languages.First(l => l.LanguageId == request.LanguageId);

            Language lang = new Language() {
                LanguageId = request.LanguageId,
                Name = request.LanguageName,
                Code = request.LanguageCode,
            };

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Languages.UpdateLanguageAsync(lang);
            await _unitOfWork.Translations.UpdateLanguageCodeAsync(existingLang.Code,request.LanguageCode);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
