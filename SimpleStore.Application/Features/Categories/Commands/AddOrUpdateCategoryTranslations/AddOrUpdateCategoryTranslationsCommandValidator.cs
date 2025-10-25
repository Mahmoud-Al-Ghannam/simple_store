using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddOrUpdateCategoryTranslations {
    public class AddOrUpdateCategoryTranslationsCommandValidator : AbstractValidator <AddOrUpdateCategoryTranslationsCommand> {
        public AddOrUpdateCategoryTranslationsCommandValidator() {
            RuleFor(c => c.CategoryTranslations).NotEmpty().NotNull();
            RuleForEach(c => c.CategoryTranslations).ChildRules(t => {
                t.RuleFor(c => c.Name).NotNull().MaximumLength(CoreConstants.Category.MaxNameLength);
            });
        }
    }
}
