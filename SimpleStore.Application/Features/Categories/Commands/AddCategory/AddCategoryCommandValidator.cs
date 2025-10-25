using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Commands.AddCategory {
    public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand> {
        public AddCategoryCommandValidator() {
            RuleFor(c => c.Translations).NotEmpty().NotNull();
            RuleForEach(c => c.Translations)
                .ChildRules(item => {
                    item.RuleFor(i => i.Name)
                    .MaximumLength(CoreConstants.Category.MaxNameLength);
                });
        }
    }
}
