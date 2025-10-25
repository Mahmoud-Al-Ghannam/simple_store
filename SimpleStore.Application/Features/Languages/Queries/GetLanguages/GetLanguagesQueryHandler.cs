using MediatR;
using SimpleStore.Application.Common;
using SimpleStore.Application.Common.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Queries.GetLanguages {
    public class GetLanguagesQueryHandler : IRequestHandler<GetLanguagesQuery, IEnumerable<Language>> {

        private readonly IUnitOfWork _unitOfWork;

        public GetLanguagesQueryHandler(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Language>> Handle(GetLanguagesQuery request, CancellationToken cancellationToken) {
            return await _unitOfWork.Languages.GetLanguagesAsync();
        }
    }
}
