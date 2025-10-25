using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.AddOrUpdateProductTranslations {
    public class AddOrUpdateProductTranslationsCommandValidator : AbstractValidator<AddOrUpdateProductTranslationsCommand> {
        public AddOrUpdateProductTranslationsCommandValidator() {
            RuleFor(c => c.ProductTranslations)
                .NotEmpty()
                .NotNull();

            RuleForEach(c => c.ProductTranslations)
                .ChildRules(t => {
                    t.RuleFor(c => c.Name)
                    .NotNull()
                    .MaximumLength(CoreConstants.Product.MaxNameLength);

                    t.RuleFor(c => c.Description)
                    .NotNull()
                    .MaximumLength(CoreConstants.Product.MaxDescriptionLength);
                });
        }
    }
}
