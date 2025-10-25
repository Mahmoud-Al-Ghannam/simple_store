using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Sellers.Commands.SignUpSeller {
    public class SignUpSellerCommandValidator : AbstractValidator<SignUpSellerCommand> {
        public SignUpSellerCommandValidator() {
            RuleFor(c => c.Username)
                .NotNull()
                .NotEmpty()
                .MinimumLength(CoreConstants.User.MinUsernameLength)
                .MaximumLength(CoreConstants.User.MaxUsernameLength);

            RuleFor(c => c.Username)
                .Must(u => Regex.IsMatch(u, @"^[a-zA-Z0-9_]+$"))
                .WithMessage("Username must only contain letters, numbers and underscore (_)");

            RuleFor(c => c.Password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(CoreConstants.User.MinPasswordLength)
                .MaximumLength(CoreConstants.User.MaxPasswordLength);

            RuleFor(c => c.Email)
                .NotNull()
                .NotEmpty()
                .EmailAddress();
        }
    }
}
