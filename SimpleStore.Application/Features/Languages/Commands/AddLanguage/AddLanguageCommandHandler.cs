using MediatR;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Commands.AddLanguage {
    public class AddLanguageCommandHandler : IRequestHandler<AddLanguageCommand, int> {

        private readonly IUnitOfWork _unitOfWork;

        public AddLanguageCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(AddLanguageCommand request, CancellationToken cancellationToken) {
            if (await _unitOfWork.Languages.DoesLanguageExistByCodeAsync(request.LanguageCode)) {
                throw new AlreadyExistsEntityException(nameof(Language), nameof(Language.Code), request.LanguageCode);
            }

            if (await _unitOfWork.Languages.DoesLanguageExistByNameAsync(request.LanguageName)) {
                throw new AlreadyExistsEntityException(nameof(Language), nameof(Language.Name), request.LanguageName);
            }

            Language lang = new Language() {
                Name = request.LanguageName,
                Code = request.LanguageCode
            };

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Languages.AddLanguageAsync(lang);
            await _unitOfWork.CommitTransactionAsync();
            return lang.LanguageId;
        }
    }
}
