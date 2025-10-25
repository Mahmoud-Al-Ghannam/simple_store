using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common.Exceptions {
    public class AlreadyExistsEntityException : BadRequestException {
        public AlreadyExistsEntityException(string entityType, string fieldName, string fieldValue)
            : base($"The {entityType.ToLower()} with '{fieldName.ToLower()}' = '{fieldValue.ToLower()}' is already exists") { }
    }
}
