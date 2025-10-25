using Microsoft.AspNetCore.Http;
using SimpleStore.Application.Common.Exceptions;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Services {
    public class CurrentUserService : ICurrentUserService {

        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ClaimsPrincipal? _user;
        public CurrentUserService(IHttpContextAccessor contextAccessor) {
            _contextAccessor = contextAccessor;
            _user = _contextAccessor.HttpContext?.User;
        }

        public int? UserId {
            get {
                Claim? userIdClaim = _user?.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                return int.TryParse(userIdClaim?.Value,out int userId) ? userId : null;
            }
        }
        public string? Username {
            get {
                Claim? usernameClaim = _user?.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name);
                return usernameClaim?.Value;
            }
        }

        public ClaimsPrincipal? User => _contextAccessor.HttpContext?.User;
        
        public IEnumerable<UserRoles> GetCurrentUserRoles() {
            return User?.FindAll(ClaimTypes.Role)
                .Select(c => Enum.Parse<UserRoles>(c.Value))
                .ToList() ?? [];
        }

        public bool IsInRole(UserRoles role) {
            if (User == null) return false;
            return User.IsInRole(role.ToString());
        }

        public void EnsureInRole(UserRoles role) {
            if (!IsInRole(role)) {
                throw new ForbiddenAccessException($"Required role: {role}");
            }
        }

        public bool HasAnyRole(IEnumerable<UserRoles> roles) {
            var userRoles = GetCurrentUserRoles();
            return userRoles.Any(r => roles.Contains(r));
        }

        public void EnsureHasAnyRole(IEnumerable<UserRoles> roles) {
            if (!HasAnyRole(roles)) {
                throw new ForbiddenAccessException($"Required one of roles: {string.Join(", ",roles)}");
            }
        }


    }
}
