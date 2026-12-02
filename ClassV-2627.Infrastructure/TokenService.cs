using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClassV_2627.Interfaces;
using GlassV_2627.Models;
using Microsoft.Extensions.Configuration;

public class TokenService : ITokenService
{
    private readonly IConfiguration configuration;
    private readonly UserManager<User> userManager;
 
    public TokenService(
        IConfiguration configuration,
        UserManager<User> userManager)
    {
        this.configuration = configuration;
        this.userManager = userManager;
    }
 
    public async Task<string> GenerateTokenAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        var roles = await userManager.GetRolesAsync(user);
 
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
 
        foreach (string role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
 
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
 
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);
 
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                configuration.GetValue<int>("Jwt:ExpirationInMinutes")),
            signingCredentials: credentials);
 
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}