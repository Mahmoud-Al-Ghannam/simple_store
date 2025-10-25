using MediatR;
using SimpleStore.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Features.Languages.Commands.AddLanguage {
    public class AddLanguageCommand : IRequest<int>{
        public string LanguageName { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty;
    }
}
