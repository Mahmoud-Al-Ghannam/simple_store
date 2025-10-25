using MediatR;
using SimpleStore.Application.DTOs;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Categories.Queries.GetCategory {
    public class GetCategoryQuery : IRequest<CategoryDTO> {
        public int CategoryId { get; set; }
    }
}
