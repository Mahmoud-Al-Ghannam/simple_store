using MediatR;
using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.AddOrUpdateBrandTranslations {
    public class AddOrUpdateBrandTranslationsCommand : IRequest<Unit>{
        public int BrandId { get; set; }
        public List<BrandTranslationDTO> BrandTranslations { get; set; }
    }
}
