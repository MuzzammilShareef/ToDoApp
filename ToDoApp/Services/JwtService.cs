using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Data;
using ToDoApp.Interface;
using ToDoApp.Models.Api;

namespace ToDoApp.Services
{
    public class JwtService : IJwtServices
    {
        private readonly string _connectionString;
        private readonly TaskToDoContext _dbContext;
        private readonly IConfiguration _configuration;
        public JwtService(TaskToDoContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        public async Task<LoginResponseModel?> Authentication(LoginRequestModel request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }

            var userAccount = await _dbContext.UsersAccounts.FirstOrDefaultAsync(x => x.UserName == request.UserName);
            if (userAccount is null || !PasswordHashHandler.VerifyPassword(request.Password, userAccount.Password))
            {
                return null;
            }

            // Retrieve roles for the user from your user roles table (assuming you have a Roles navigation or relevant table)
            var roles = await _dbContext.UserRoles
                          .Where(ur => ur.UserAccountId == userAccount.Id)
                          .Select(ur => ur.Role.Name) // Adjust property names as per your model
                          .ToListAsync();

            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = _configuration["JwtConfig:Key"];
            var TokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
            if (TokenValidityMins <= 0) TokenValidityMins = 30;
            var TokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(TokenValidityMins);

            // Creating claims including roles:
            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Name, request.UserName)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim("roles", role));  // Make sure claim type "roles" matches your JWT config RoleClaimType
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = TokenExpiryTimeStamp,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            return new LoginResponseModel
            {
                AccessToken = accessToken,
                UserName = request.UserName,
                ExpiresIn = (int)TokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds
            };
        }

    }
}
