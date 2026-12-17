using ErrorOr;
using LibraryManagement.API.DTOs.Members;
using LibraryManagement.API.DTOs.Users;

namespace LibraryManagement.API.Services.Contracts
{
    public interface IAuthenticationService
    {
        Task<ErrorOr<ReadMemberDto>> RegisterMemberAsync(
            RegisterMemeberUserDto registerDto);

        Task<ErrorOr<string>> LoginAsync(
            LoginDto loginDto);
    }
}
