using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common {
    public static class AppConstants {

        public static class Pagination {
            public const int DefaultPageNumber = 1;
            public const int MinPageNumber = 1;

            public const int DefaultPageSize = 10;
            public const int MaxPageSize = 100;
            public const int MinPageSize = 1;
        }

        public static class FileSettings {
            public static readonly IReadOnlyList<string> AllowedImageExtensions = ["jpg","jpeg","png"];
            public static int MaxImageFileSizeBytes = 5 * 1024 * 1024;  // 5MB
        }

    }
}
