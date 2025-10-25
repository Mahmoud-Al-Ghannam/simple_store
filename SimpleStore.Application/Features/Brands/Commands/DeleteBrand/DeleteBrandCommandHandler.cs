using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.DeleteBrand {
    public class DeleteBrandCommandHandler : IRequestHandler<DeleteBrandCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;

        public DeleteBrandCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteBrandCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Brands.DoesBrandExistsAsync(request.BrandId)) {
                throw new NotFoundEntityException(nameof(Brand), nameof(Brand.BrandId), request.BrandId.ToString());
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Brands.DeleteBrandAsync(request.BrandId);
            await _unitOfWork.Translations.DeleteAllTranslationsForEntityAsync(nameof(Brand), request.BrandId);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }
    }
}
