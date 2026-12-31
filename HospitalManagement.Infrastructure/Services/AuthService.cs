
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using HospitalManagement.Application.DTOs;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Infrastructure.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HospitalManagement.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly HospitalDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        HospitalDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _configuration = configuration;
    }

    // ==========================================
    // USER REGISTRATION
    // ==========================================

    public async Task<string> RegisterAsync(RegisterDto registerDto)
    {
        // Check whether the email already exists.
        var existingUser = await _userManager.FindByEmailAsync(
            registerDto.Email
        );

        if (existingUser != null)
        {
            return "Email is already registered.";
        }

        // Create Identity user.
        var user = new ApplicationUser
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            FullName = registerDto.FullName,
            PhoneNumber = registerDto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(
            user,
            registerDto.Password
        );

        if (!result.Succeeded)
        {
            return string.Join(
                ", ",
                result.Errors.Select(error => error.Description)
            );
        }

        // Public registration always assigns Patient role.
        const string patientRole = "Patient";

        if (!await _roleManager.RoleExistsAsync(patientRole))
        {
            var roleResult = await _roleManager.CreateAsync(
                new IdentityRole(patientRole)
            );

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                return "Unable to create Patient role.";
            }
        }

        // Assign Patient role.
        var addRoleResult = await _userManager.AddToRoleAsync(
            user,
            patientRole
        );

        if (!addRoleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            return "Unable to assign Patient role.";
        }

        // Create patient profile and link it to Identity user.
        var patient = new Patient
        {
            Name = registerDto.FullName,
            Age = registerDto.Age,
            Email = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber,
            Gender = registerDto.Gender,
            UserId = user.Id
        };

        _context.Patients.Add(patient);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            await _userManager.DeleteAsync(user);

            return "Unable to create patient profile.";
        }

        return "User registered successfully.";
    }

    // ==========================================
    // USER LOGIN
    // ==========================================

    public async Task<string?> LoginAsync(LoginDto loginDto)
    {
        // Find user by email.
        var user = await _userManager.FindByEmailAsync(
            loginDto.Email
        );

        if (user == null)
        {
            return null;
        }

        // Validate password.
        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            loginDto.Password
        );

        if (!passwordValid)
        {
            return null;
        }

        // Get assigned roles.
        var roles = await _userManager.GetRolesAsync(user);

        // Create JWT claims.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // Read JWT secret key.
        var secretKey = _configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException(
                "JWT signing key is missing from configuration."
            );
        }

        var keyBytes = Convert.FromBase64String(secretKey);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT signing key must contain at least 32 bytes."
            );
        }

        var key = new SymmetricSecurityKey(keyBytes);

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        // Read issuer and audience.
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];

        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException(
                "JWT issuer or audience configuration is missing."
            );
        }

        // Generate JWT.
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(
                    _configuration["Jwt:ExpiryMinutes"] ?? "60"
                )
            ),
            signingCredentials: credentials
        );

        // Return JWT string.
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
