using MediatR;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddCategory {
    public class AddCategoryCommand : IRequest<int> {
        public int? ParentCategoryId { get; set; }
        public IEnumerable<CategoryTranslationDTO> Translations { get; set; }
    }
}
