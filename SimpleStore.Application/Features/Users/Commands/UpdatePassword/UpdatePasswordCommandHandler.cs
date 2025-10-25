using MediatR;
using Microsoft.AspNetCore.Identity;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.UpdatePassword {
    public class UpdatePasswordCommandHandler : IRequestHandler<UpdatePasswordCommand,Unit> {

        private readonly IUnitOfWork _unitOfWork;

        public UpdatePasswordCommandHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken) {
            if (!await _unitOfWork.Users.DoesUserExistsByUsernameAsync(request.Username)) {
                throw new NotFoundEntityException(nameof(Seller));
            }

            User? user = await _unitOfWork.Users.GetUserByUsernameAsync(request.Username);
            if (user == null) throw new LoadingDataFromDatabaseException();

            PasswordHasher<object> passwordHasher = new PasswordHasher<object>();
            PasswordVerificationResult passwordVerificationResult = passwordHasher.VerifyHashedPassword(null, user.HashPassword, request.OldPassword);
            if (passwordVerificationResult == PasswordVerificationResult.Failed) throw new NotFoundEntityException(nameof(User));

            string newPasswordHashed = passwordHasher.HashPassword(null, request.NewPassword);
            user.HashPassword = newPasswordHashed;

            await _unitOfWork.Users.UpdateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
