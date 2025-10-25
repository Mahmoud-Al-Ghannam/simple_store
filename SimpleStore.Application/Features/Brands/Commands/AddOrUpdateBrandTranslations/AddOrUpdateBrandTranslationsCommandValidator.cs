using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Brands.Commands.AddOrUpdateBrandTranslations {
    public class AddOrUpdateBrandTranslationsCommandValidator : AbstractValidator <AddOrUpdateBrandTranslationsCommand> {
        public AddOrUpdateBrandTranslationsCommandValidator() {
            RuleFor(c => c.BrandTranslations).NotEmpty().NotNull();
            RuleForEach(c => c.BrandTranslations).ChildRules(t => {
                t.RuleFor(c => c.Name).NotNull().MaximumLength(CoreConstants.Brand.MaxNameLength);
            });
        }
    }
}
