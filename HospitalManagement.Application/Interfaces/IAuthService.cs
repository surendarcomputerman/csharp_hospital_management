
using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterDto registerDto);

    Task<string?> LoginAsync(LoginDto loginDto);
}
