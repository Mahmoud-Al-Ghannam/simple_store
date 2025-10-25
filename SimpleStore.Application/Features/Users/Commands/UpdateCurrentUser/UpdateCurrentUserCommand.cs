using MediatR;
using Microsoft.AspNetCore.Http;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateCurrentUserCommand : IRequest<Unit>
    {
        public string Email { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
        public string? LanguageCode { get; set; }
    }
}
