using SimpleStore.Core.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Constants {
    public static class CoreConstants {

        public static class UserRoles {
            public const string User = "User";
            public const string Admin = "Admin";
            public const string Seller = "Seller";
        }

        public static class Brand {
            public const int MaxNameLength = 100;
        }

        public static class Category {
            public const int MaxNameLength = 100;
        }

        public static class Language {
            public const int MaxNameLength = 100;
            public const int MaxCodeLength = 10;
        }

        public static class Product {
            public const int MinProductOptionsCount = 1;
            public const int MaxNameLength = 100;
            public const int MaxDescriptionLength = 500;
            public const int MinInventory = 1;
            public const double MinPrice = 0;
            public const double MinWeight = 0;
        }

        public static class User {
            public const int MinUsernameLength = 8;
            public const int MaxUsernameLength = 50;
            public const int MinPasswordLength = 8;
            public const int MaxPasswordLength = 50;
        }
    }
}
