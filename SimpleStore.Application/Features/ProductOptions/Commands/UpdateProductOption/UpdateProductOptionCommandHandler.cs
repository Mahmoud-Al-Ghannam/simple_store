using MediatR;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptions.Commands.UpdateProductOption {
    public class UpdateProductOptionCommandHandler : IRequestHandler<UpdateProductOptionCommand,Unit> {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public UpdateProductOptionCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService) {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(UpdateProductOptionCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.ProductOptions.DoesProductOptionExistsAsync(request.ProductOptionId)) {
                throw new NotFoundEntityException(nameof(ProductOption), nameof(ProductOption.ProductOptionId), request.ProductOptionId.ToString());
            }

            ProductOption? existingOption = await _unitOfWork.ProductOptions.GetProductOptionAsync(request.ProductOptionId);
            if (existingOption == null) {
                throw new LoadingDataFromDatabaseException();
            }

            existingOption.Size = request.Size;
            existingOption.WeightUnit = request.WeightUnit;
            existingOption.Weight = request.Weight;
            existingOption.Price = request.Price;
            existingOption.Color = request.Color;
            existingOption.Inventory = request.Inventory;


            using var transaction = await _unitOfWork.BeginTransactionAsync();
            await _ValidatePermissionAsync(request.ProductOptionId);
            await _unitOfWork.ProductOptions.UpdateProductOptionAsync(existingOption);
            await _unitOfWork.CommitTransactionAsync();

            return Unit.Value;
        }

        private async Task _ValidatePermissionAsync(int productOptionId) {
            _currentUserService.EnsureHasAnyRole([UserRoles.Seller, UserRoles.Admin]);

            if (_currentUserService.UserId == null) throw new UnauthorizedAccessException();
            int currentUserId = _currentUserService.UserId.Value;

            if (!_currentUserService.IsInRole(UserRoles.Admin)) {
                int? userId = await _unitOfWork.ProductOptions.GetUserIdAsync(productOptionId);

                if (userId == null) throw new LoadingDataFromDatabaseException();
                if (userId != currentUserId) throw new ForbiddenAccessException($"Product option with id = {productOptionId} is for user with id = {userId} and not with id = {currentUserId}");
            }
        }
    }
}
