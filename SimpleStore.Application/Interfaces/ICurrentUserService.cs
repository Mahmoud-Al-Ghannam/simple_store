using SimpleStore.Core.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Application.Interfaces {
    public interface ICurrentUserService {
        public int? UserId { get; }
        public string? Username { get; }

        public ClaimsPrincipal? User { get; }

        public IEnumerable<UserRoles> GetCurrentUserRoles();
        public bool IsInRole(UserRoles role);
        public void EnsureInRole(UserRoles role);

        public bool HasAnyRole(IEnumerable<UserRoles> roles);
        public void EnsureHasAnyRole(IEnumerable<UserRoles> roles);
    }
}
