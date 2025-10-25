using MediatR;
using Microsoft.AspNetCore.Http;
using SimpleStore.Application.DTOs.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Sellers.Commands.SignUpSeller
{
    public class SignUpSellerCommand : IRequest<SellerSignUpResponseDTO> {
        public string Password { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
        public string? LanguageCode { get; set; }
    }
}
