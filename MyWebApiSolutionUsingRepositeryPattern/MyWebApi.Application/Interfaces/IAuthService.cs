using MyWebApi.Application.DTOs.Authentication;


namespace MyWebApi.Application.Interfaces
{
    public interface IAuthService
    {
        //Task<AuthenticationResponseDto> LoginAsync(LoginDto loginDto);
        Task RegisterStudentAsync(RegisterStudentDto registerDto);
    }
}
