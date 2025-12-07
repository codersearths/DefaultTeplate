
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class JwtTokensService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtTokensService> _logger;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEmplyee _emplyeeService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtTokensService(IConfiguration configuration, ILogger<JwtTokensService> logger, IPasswordHasher passwordHasher, IEmplyee emplyeeService, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _logger = logger;
            _passwordHasher = passwordHasher;
            _emplyeeService = emplyeeService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GenerateJwtToken(Emplyee emplyee)
        {
            try
            {
                string Audience = string.Empty;
                Audience = emplyee.status == 0 ? "Admin" :
           emplyee.status == 2 ? "Member" :
           "Admin";

                var key = _configuration["JwtSettings:Key"] ?? throw new ArgumentNullException("JwtSettings:Key is missing");
                var keyBytes = Encoding.UTF8.GetBytes(key);
                var tokenHandler = new JwtSecurityTokenHandler();
                var issuer = _configuration["JwtSettings:Issuer"];
                var expiryInMinutes = int.TryParse(_configuration["JwtSettings:TokenExpiryInMinutes"], out int expiry) ? expiry : 60;
                var claims = new List<Claim>
                {
                    new Claim("UserName",emplyee.Name ?? string.Empty),
                    new Claim("UserId",emplyee.e_id.ToString() ?? string.Empty),
                    new Claim("UserEmail",emplyee.Email.ToString() ?? string.Empty),
                };

                if (emplyee.UserRoles != null && emplyee.UserRoles.Any())
                {
                    foreach (var Roles in emplyee.UserRoles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, Roles.RoleID.ToString()));
                        claims.Add(new Claim(ClaimTypes.Role, Roles.RoleName.ToString()));
                    }
                }
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(expiryInMinutes),
                    Issuer = issuer,
                    Audience = Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (SecurityTokenException ex)
            {
                _logger.LogError($"Token generation error: {ex}");
                return string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Token generation error: {ex}");
                return string.Empty;
            }
        }



        public async Task<string> GenerateRefreshToken(Emplyee emplyee)
        {
            var expiryInMinutes = long.TryParse(_configuration["JwtSettings:RefreshExpiryInMinutes"], out long expiry) ? expiry : 5760;
            var dt = DateTimeOffset.UtcNow.AddMinutes(expiryInMinutes);
            var tokenHendler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Key"] ?? throw new ArgumentNullException("JwtSettings:Key is missing"));

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, emplyee.Name ?? string.Empty),
    new Claim(ClaimTypes.NameIdentifier, emplyee.e_id.ToString() ?? string.Empty),
    new Claim(ClaimTypes.Email, emplyee.Email ?? string.Empty),
};



            if (emplyee.UserRoles != null && emplyee.UserRoles.Any())
            {
                foreach (var Roles in emplyee.UserRoles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, Roles.RoleID.ToString()));
                    claims.Add(new Claim(ClaimTypes.Role, Roles.RoleName.ToString()));
                }
            }



            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = dt.DateTime,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var rTokenDesc = tokenHendler.CreateToken(tokenDescriptor);
            var token = tokenHendler.WriteToken(rTokenDesc);
            await _emplyeeService.UpdateRefreshToken(emplyee, token, dt.ToUnixTimeMilliseconds());
            return token;
        }
        public async Task<(bool, string)> RefreshAccessToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Key"]!);
            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                }, out SecurityToken validatedToken);
                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
             ?? principal.FindFirst("nameid")?.Value;
                var email = principal.FindFirst(ClaimTypes.Email)?.Value;

                var username = principal.Identity?.Name;  // maps to "unique_name"

                var values = principal.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList();
                var roles = new List<EmployeeRole>();

                for (int i = 0; i < values.Count; i += 2)
                {
                    if (int.TryParse(values[i], out int id))
                    {
                        string name = (i + 1) < values.Count ? values[i + 1] : "Default";

                        roles.Add(new EmployeeRole
                        {
                            RoleID = id,
                            RoleName = name
                        });
                    }
                }


                var sessionRoles = _httpContextAccessor.HttpContext?.Session.GetString("RoleName");

                var sessionRoleList = sessionRoles?
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .ToList() ?? new List<string>();

                if (userId != _httpContextAccessor?.HttpContext?.Session?.GetInt32("EmpId").ToString())
                {
                    return (false, "Invalid Refress token");
                }
                else if (string.IsNullOrEmpty(username) && username != _httpContextAccessor?.HttpContext?.Session?.GetString("EmpName"))
                {
                    return (false, "Invalid Refress token");
                }
                else if (string.IsNullOrEmpty(email) && email != _httpContextAccessor?.HttpContext?.Session?.GetString("EmpEmail"))
                {
                    return (false, "Invalid Refress token");
                }
                else if (!roles.Any(r => sessionRoleList.Contains(r.RoleName)))
                {
                    return (false, "Invalid Refress token");
                }

                var currentUTCTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var user = await _emplyeeService.GetUserDetailsAsync(int.Parse(userId!), email, username, roles);
                return (true, await GenerateJwtToken(user));
            }
            catch
            {
                return (false, "Invalid Refress token");
            }
        }

        private string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(token)));
        }
    }
}
