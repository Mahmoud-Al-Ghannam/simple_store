using MediatR;
using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.AddOrUpdateProductTranslations {
    public class AddOrUpdateProductTranslationsCommand : IRequest<Unit> {
        public int ProductId { get; set; }
        public List<ProductTranslationDTO> ProductTranslations { get; set; }
    }
}
