using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Common {
    public static class RootPaths {
        public static string UserImagesPath => Path.Combine("users","images");
        public static string BrandLogosPath => Path.Combine("brands", "logos");
        public static string ProductImagesPath => Path.Combine("products", "images");
    }
}
