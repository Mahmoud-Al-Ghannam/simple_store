using FluentValidation;
using SimpleStore.Application.Features.Users.Commands.UpdateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Users.Commands.UpdateCurrentUser {
    public class UpdateCurrentUserCommandValidator : AbstractValidator <UpdateCurrentUserCommand> {
        public UpdateCurrentUserCommandValidator() {
            RuleFor(c => c.Email)
                .NotNull()
                .NotEmpty()
                .EmailAddress();
        }
    }
}
