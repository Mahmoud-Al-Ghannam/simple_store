using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.UpdatePassword {
    public class UpdatePasswordCommandValidator : AbstractValidator <UpdatePasswordCommand> {

        public UpdatePasswordCommandValidator() {
            RuleFor(c => c.Username)
                    .NotNull()
                    .NotEmpty()
                    .MinimumLength(CoreConstants.User.MinUsernameLength)
                    .MaximumLength(CoreConstants.User.MaxUsernameLength);

            RuleFor(c => c.Username)
                .Must(u => Regex.IsMatch(u, @"^[a-zA-Z0-9_]+$"))
                .WithMessage("Username must only contain letters, numbers and underscore (_)");


            RuleFor(c => c.OldPassword)
                .NotNull()
                .NotEmpty()
                .MinimumLength(CoreConstants.User.MinPasswordLength)
                .MaximumLength(CoreConstants.User.MaxPasswordLength);

            RuleFor(c => c.NewPassword)
                .NotNull()
                .NotEmpty()
                .MinimumLength(CoreConstants.User.MinPasswordLength)
                .MaximumLength(CoreConstants.User.MaxPasswordLength);
        }
    }
}
