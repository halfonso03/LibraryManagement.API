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
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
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

        public async Task<ErrorOr<ReadMemberDto>> RegisterMemberAsync(RegisterMemberUserDto registerDto)
        {

            using var transaction = await dbContext.Database.BeginTransactionAsync();

            var userRegistrationResult = await RegisterUserAsync(
               registerDto.Email,
               registerDto.Password,
               Roles.Member);

            if (userRegistrationResult.IsError)
            {
                return userRegistrationResult.FirstError;
            }

            var user = userRegistrationResult.Value;

            Member member = new Member
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                IsActive = true,
                UserId = userRegistrationResult.Value.Id
            };

            dbContext.Members.Add(member);

            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return mapper.ToReadDto(member);
        }

        private async Task<ErrorOr<ApplicationUser>> RegisterUserAsync(
            string email, string password, string role)
        {
            var user = new ApplicationUser
            {
                Email = email,
                UserName = email
            };

            var result = await userManager.CreateAsync(user, password);


            await userManager.AddToRoleAsync(user, role);

            return user;
        }

        public async Task<ErrorOr<Created>> RegisterLibrarianAsync(
            RegisterLibrarianUserDto registerDto)
        {
            var userRegistrationResult = await RegisterUserAsync(
                registerDto.Email,
                registerDto.Password,
                Roles.Librarian);

            if (userRegistrationResult.IsError)
            {
                return userRegistrationResult.FirstError;
            }

            return Result.Created;
        }
    }
}
