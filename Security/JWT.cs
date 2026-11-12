using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CreCraftStudios.HunterReborn.Gameserver.Security
{
    public class JWT
    {
        private readonly static string secret = "MY_VERY_LONG_KEY_TO_BE_USED_SO_HELP_ME_THOMAS";

        public static string Create() {
            var now = DateTime.UtcNow;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim("thehunter_classic_id", "6"),
                new Claim("iss", "theHunter classic ApiV1"),
                new Claim("ip", "127.0.0.1"),
                new Claim("jti", Guid.NewGuid().ToString()),
                new Claim("iat", new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                notBefore: now.AddMinutes(-15).ToUniversalTime(),
                expires: now.AddMinutes(30).ToUniversalTime(),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}