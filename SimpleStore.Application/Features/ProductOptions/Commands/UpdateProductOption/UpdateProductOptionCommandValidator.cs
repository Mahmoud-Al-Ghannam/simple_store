using FluentValidation;
using SimpleStore.Core.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.ProductOptions.Commands.UpdateProductOption {
    public class UpdateProductOptionCommandValidator : AbstractValidator <UpdateProductOptionCommand>{
        public UpdateProductOptionCommandValidator() {
            RuleFor(c => c.Price)
                .NotNull()
                .GreaterThanOrEqualTo(CoreConstants.Product.MinPrice);

            RuleFor(c => c.Weight)
                .NotNull()
                .GreaterThanOrEqualTo(CoreConstants.Product.MinWeight);

            RuleFor(c => c.Inventory)
                .NotNull()
                .GreaterThanOrEqualTo(CoreConstants.Product.MinInventory);
        } 
    }
}
