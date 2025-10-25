using FluentValidation;
using SimpleStore.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Products.Queries.GetProducts {
    public class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>{
        public GetProductsQueryValidator() {
            RuleFor(q => q.Page)
                .NotNull()
                .GreaterThanOrEqualTo(AppConstants.Pagination.MinPageNumber);

            RuleFor(q => q.Limit)
                .NotNull()
                .GreaterThanOrEqualTo(AppConstants.Pagination.MinPageSize)
                .LessThanOrEqualTo(AppConstants.Pagination.MaxPageSize);
        }
    }
}
