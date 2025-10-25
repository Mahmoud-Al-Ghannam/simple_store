using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Queries.GetCategories {
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IEnumerable<CategoryDTO>> {
        
        private readonly IUnitOfWork _unitOfWork;

        public GetCategoriesQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CategoryDTO>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) {
            var categories = await _unitOfWork.Categories.GetCategoriesAsync(request.Page,request.Limit);
            return categories.Select(category => new CategoryDTO { 
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Translations = category.Translations,
            });
        }
    }
}
