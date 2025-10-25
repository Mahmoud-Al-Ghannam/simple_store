using FluentValidation;
using SimpleStore.Core.Constants;
using SimpleStore.Core.DTOs.TranslationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.AddBrand {
    public class AddBrandCommandValidator : AbstractValidator<AddBrandCommand>{
        public AddBrandCommandValidator() {
            RuleFor(c => c.Translations).NotEmpty().NotNull();
            RuleForEach(c => c.Translations).ChildRules(t => {
                t.RuleFor(c => c.Name).NotNull().MaximumLength(CoreConstants.Brand.MaxNameLength);
            });
        }
    }
}
