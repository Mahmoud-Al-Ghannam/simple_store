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

namespace SimpleStore.Application.Features.Languages.Commands.DeleteLanguage {
    internal class DeleteLanguageCommandHandler : IRequestHandler<DeleteLanguageCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;

        public DeleteLanguageCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteLanguageCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Languages.DoesLanguageExistByIdAsync(request.LanguageId)) {
                throw new NotFoundEntityException(nameof(Language), nameof(Language.LanguageId), request.LanguageId.ToString());
            }

            Language? existingLang = await _unitOfWork.Languages.GetLanguageAsync(request.LanguageId);
            if (existingLang == null) {
                throw new LoadingDataFromDatabaseException();
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Languages.DeleteLanguageAsync(request.LanguageId);
            await _unitOfWork.Translations.DeleteAllTranslationsForLanguageAsync(existingLang.Code);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
