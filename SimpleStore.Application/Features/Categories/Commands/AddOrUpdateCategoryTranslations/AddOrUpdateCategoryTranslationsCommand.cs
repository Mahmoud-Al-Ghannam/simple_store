using MediatR;
using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddOrUpdateCategoryTranslations {
    public class AddOrUpdateCategoryTranslationsCommand : IRequest<Unit> {

        public int CategoryId { get; set; }
        public List<CategoryTranslationDTO> CategoryTranslations { get; set; }  
    }
}
