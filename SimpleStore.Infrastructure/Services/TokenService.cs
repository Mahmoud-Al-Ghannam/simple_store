using Microsoft.Exchange.WebServices.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using SimpleStore.Application.Common.Options;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Services
{
    public class TokenService : ITokenService {

        private readonly JwtOption _jwtOption;

        public TokenService(JwtOption jwtOption) {
            _jwtOption = jwtOption;
        }

        public string GenerateJwtToken(User user, IEnumerable<UserRoles> roles) {
            List<Claim> claims =
            [
                new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
                new Claim(ClaimTypes.Name,user.Username),
            ];

            claims.AddRange(roles.Select(
                r => new Claim (ClaimTypes.Role, Enum.GetName(typeof(UserRoles), r) ?? "User")
            ));

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor() {
                Audience = _jwtOption.Audience,
                Issuer = _jwtOption.Issuer,
                Expires = DateTime.UtcNow.AddMinutes(_jwtOption.LifeTimeMin),

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOption.Key)),
                    SecurityAlgorithms.HmacSha256
                ),
                Subject = new ClaimsIdentity(claims)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            string accessToken = tokenHandler.WriteToken(token);
            return accessToken;
        }
    }
}
