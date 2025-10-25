using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Commands.UpdateLanguage {
    public class UpdateLanguageCommandValidator : AbstractValidator <UpdateLanguageCommand> {
        public UpdateLanguageCommandValidator() {
            RuleFor(c => c.LanguageName)
                .NotEmpty()
                .MaximumLength(CoreConstants.Language.MaxNameLength);

            RuleFor(c => c.LanguageCode)
                .NotEmpty()
                .MaximumLength(CoreConstants.Language.MaxCodeLength);
        }
    }
}
