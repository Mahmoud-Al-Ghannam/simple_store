using MediatR;
using SimpleStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Queries.GetCategories {
    public class GetCategoriesQuery : IRequest<IEnumerable<CategoryDTO>> {
        public int Page { get; set; }
        public int Limit { get; set; }
    }
}
