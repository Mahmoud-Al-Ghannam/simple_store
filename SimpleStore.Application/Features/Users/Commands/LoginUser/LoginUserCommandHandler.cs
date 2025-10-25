using MediatR;
using Microsoft.AspNetCore.Identity;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.DTOs.User;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.LoginUser
{
    internal class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, UserLoginResponseDTO>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public LoginUserCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<UserLoginResponseDTO> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.Users.DoesUserExistsByUsernameAsync(request.Username))
            {
                throw new NotFoundEntityException(nameof(Seller));
            }

            User? user = await _unitOfWork.Users.GetUserByUsernameAsync(request.Username);
            if (user == null) throw new LoadingDataFromDatabaseException();

            PasswordHasher<object> passwordHasher = new PasswordHasher<object>();
            PasswordVerificationResult passwordVerificationResult = passwordHasher.VerifyHashedPassword(null, user.HashPassword, request.Password);

            if (passwordVerificationResult == PasswordVerificationResult.Failed) throw new NotFoundEntityException(nameof(User));

            var roles = await _unitOfWork.Users.GetUserRolesAsync(user.UserId);
            string jwt = _tokenService.GenerateJwtToken(user, roles);

            return new UserLoginResponseDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                JwtToken = jwt,
            };
        }
    }
}
