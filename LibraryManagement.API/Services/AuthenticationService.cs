using ErrorOr;
using LibraryManagement.Api.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Members;
using LibraryManagement.API.DTOs.Users;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Errors;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.API.Services
{
    public class AuthenticationService(
        UserManager<ApplicationUser> userManager,
        LibraryDbContext dbContext,
        IOptions<JwtSettings> jwtSettings,
        MemberMapper mapper) : IAuthenticationService
    {
        public async Task<ErrorOr<string>> LoginAsync(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);

            if (user is null)
            {
                return AuthenticationErrors.InvalidCredentials();
            }

            var isPasswordValid = await userManager.CheckPasswordAsync(user, loginDto.Password);

            if (!isPasswordValid)
            {
                return AuthenticationErrors.InvalidCredentials();
            }

            var roles = await userManager.GetRolesAsync(user);
            var role = roles.First();

            return GenerateToken(user, role);

        }

        private string GenerateToken(ApplicationUser user, string role)
        {
            var claims = new List<Claim>
            {
                new (JwtRegisteredClaimNames.Sub, user.Id),
                new (JwtRegisteredClaimNames.Email, user.Email),
                new (ClaimTypes.Role, role),
            };


            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Value.Key));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings.Value.Issuer,
                audience: jwtSettings.Value.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwtSettings.Value.ExpirationMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public async Task<ErrorOr<ReadMemberDto>> RegisterMemberAsync(RegisterMemeberUserDto registerDto)
        {

            using var transaction = await dbContext.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                Email = registerDto.Email,
                UserName = registerDto.Email
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                return AuthenticationErrors.RegistrationFailed(
                    result.Errors.First().Description);
            }

            await userManager.AddToRoleAsync(user, Roles.Member);


            var member = new Member
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                IsActive = true,
                UserId = user.Id
            };


            dbContext.Members.Add(member);

            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return mapper.ToReadDto(member); 
        }
    }
}
