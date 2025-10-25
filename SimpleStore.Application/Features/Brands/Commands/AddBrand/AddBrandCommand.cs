using MediatR;
using Microsoft.AspNetCore.Http;
using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.AddBrand {

    public class AddBrandCommand : IRequest<int> {
        public string? LogoBase64 { get; set; }
        public IEnumerable<BrandTranslationDTO> Translations { get; set; }
    }
}
