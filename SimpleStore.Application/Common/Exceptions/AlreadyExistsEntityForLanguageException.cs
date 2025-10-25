using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common.Exceptions {
    public class AlreadyExistsEntityForLanguageException : BadRequestException {
        public AlreadyExistsEntityForLanguageException(string languageCode,string entityType, string fieldName, string fieldValue)
            : base($"The {entityType.ToLower()} with '{fieldName.ToLower()}' = '{fieldValue.ToLower()}' is already exists for language code = '{languageCode}'") { }

    }
}
