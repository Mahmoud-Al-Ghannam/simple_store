using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common.Exceptions {
    public class LoadingDataFromDatabaseException : Exception {
        public LoadingDataFromDatabaseException() : 
            base ("Some error occurred when loading data from database") { }
    }
}
