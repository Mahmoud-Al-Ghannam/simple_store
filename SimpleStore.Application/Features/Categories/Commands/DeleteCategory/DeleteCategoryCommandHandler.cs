using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.DeleteCategory {
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Categories.DoesCategoryExistsAsync(request.CategoryId)) {
                throw new NotFoundEntityException(nameof(Category), nameof(Category.CategoryId), request.CategoryId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Categories.DeleteCategoryAsync(request.CategoryId);
            await _unitOfWork.Translations.DeleteAllTranslationsForEntityAsync(nameof(Category), request.CategoryId);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
