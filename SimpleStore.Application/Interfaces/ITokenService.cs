using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Interfaces
{
    public interface ITokenService {
        public string GenerateJwtToken(User user, IEnumerable<UserRoles> roles);
    }
}
