using Microsoft.Extensions.Configuration;
using StaffManagerApplication.DTOs;
using StaffManagerDomain.Models;
using StaffManagerInfrastructure;
using StaffManagerInfrastructure.Data;


public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
     
    }

    public string? Login(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null) return null;

        // Vérification mot de passe
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        // Générer JWT
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = System.Text.Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);

        var claims = new List<System.Security.Claims.Claim>
    {
        new System.Security.Claims.Claim("UserId", user.Id.ToString()),
        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role),
        new System.Security.Claims.Claim("mustChangePassword", user.MustChangePassword.ToString().ToLower())
    };

        // ⚡ Ajouter EmployeeId si existant
        if (user.EmployeeId.HasValue)
            claims.Add(new System.Security.Claims.Claim("EmployeeId", user.EmployeeId.Value.ToString()));

        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature
            )
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    public bool Register(RegisterDto dto)
    {
        if (_context.Users.Any(u => u.Email == dto.Email))
            return false;

        if (dto.EmployeeId != null)
        {
            var employee = _context.Employees
                .FirstOrDefault(e => e.Id == dto.EmployeeId);

            if (employee == null)
                throw new Exception("Employee inexistant");

            if (employee.Email != dto.Email)
                throw new Exception("Email ne correspond pas à l'employé");
        }

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            EmployeeId = dto.EmployeeId
        };

        _context.Users.Add(user);
        _context.SaveChanges();
        return true;
    }
    public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.MustChangePassword = false;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<string?> ResetPasswordByAdminAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return null;

        // Générer un nouveau mot de passe temporaire
        var tempPassword = Guid.NewGuid().ToString("N").Substring(0, 8);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        user.MustChangePassword = true;

        await _context.SaveChangesAsync();

        return tempPassword; // ⚠️ DEV / TEST ONLY
    }

}

