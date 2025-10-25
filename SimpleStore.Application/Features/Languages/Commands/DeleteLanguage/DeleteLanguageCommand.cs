using MediatR;
using SimpleStore.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Commands.DeleteLanguage {
    public class DeleteLanguageCommand : IRequest<Unit> {
        public int LanguageId { get; set; }
    }
}
