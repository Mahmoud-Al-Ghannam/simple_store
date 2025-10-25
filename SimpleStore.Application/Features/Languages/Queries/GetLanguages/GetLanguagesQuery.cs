using MediatR;
using SimpleStore.Application.Common;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Queries.GetLanguages
{
    public class GetLanguagesQuery : IRequest<IEnumerable<Language>>
    {}
}
