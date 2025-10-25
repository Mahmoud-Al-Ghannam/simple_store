using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common.Exceptions {
    public class NotFoundEntityException : Exception {
        public NotFoundEntityException(string entityType,string fieldName,string fieldValue) 
            : base ($"The {entityType} with '{fieldName}' = '{fieldValue}' was not found") {}

        public NotFoundEntityException(string entityType)
         : base($"The {entityType} was not found") { }

    }
}
