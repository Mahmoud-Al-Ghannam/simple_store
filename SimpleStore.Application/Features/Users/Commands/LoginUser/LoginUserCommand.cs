using MediatR;
using SimpleStore.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.LoginUser
{
    public class LoginUserCommand : IRequest<UserLoginResponseDTO>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
