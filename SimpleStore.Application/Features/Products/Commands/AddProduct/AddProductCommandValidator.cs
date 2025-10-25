using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Commands.AddProduct {
    public class AddProductCommandValidator : AbstractValidator<AddProductCommand> {
        public AddProductCommandValidator() {
            RuleFor(c => c.Translations)
                .NotEmpty()
                .NotNull();

            RuleFor(c => c.ProductOptions)
                .NotEmpty()
                .NotNull()
                .Must(items => items.Count() >= CoreConstants.Product.MinProductOptionsCount);


            RuleForEach(c => c.Translations)
                .ChildRules(t => {
                    t.RuleFor(c => c.Name)
                        .NotNull()
                        .MaximumLength(CoreConstants.Product.MaxNameLength);

                    t.RuleFor(c => c.Description)
                        .NotNull()
                        .MaximumLength(CoreConstants.Product.MaxDescriptionLength);
                });

            RuleForEach(c => c.ProductOptions)
                .ChildRules(t => {
                    t.RuleFor(c => c.Price)
                        .NotNull()
                        .GreaterThanOrEqualTo(CoreConstants.Product.MinPrice);

                    t.RuleFor(c => c.Weight)
                        .NotNull()
                        .GreaterThanOrEqualTo(CoreConstants.Product.MinWeight);

                    t.RuleFor(c => c.Inventory)
                        .NotNull()
                        .GreaterThanOrEqualTo(CoreConstants.Product.MinInventory);
                });
        }
    }
}
