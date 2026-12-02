using ClassV_2627.DomainModel.DTOs.AuthenticationDTOs;
using ClassV_2627.Interfaces;
using GlassV_2627.Models;
using Microsoft.AspNetCore.Identity;

namespace GlassV_2627.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _siginManager;
    private readonly ITokenService _tokenService;

    public AuthenticationService(UserManager<User> userManager, SignInManager<User> siginManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _siginManager = siginManager;
        _tokenService = tokenService;
    }

    public async Task Register(RegisterDTO registerDTO)
    {
        var user = new User()
        {
            UserName = registerDTO.UserName,
            Email = registerDTO.Email,
            FirstName = registerDTO.FirstName,
            LastName = registerDTO.LastName,
            Age = registerDTO.Age,
        };

        IdentityResult userResult = await _userManager.CreateAsync(user, registerDTO.Password);

        if (!userResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ",userResult.Errors.Select(x=>x.Description)));
        }

        IdentityResult roleResult = await _userManager.AddToRoleAsync(user, "User");
        
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            throw new InvalidOperationException(string.Join(", ",roleResult.Errors.Select(x=>x.Description)));
        }
    }

    public async Task<string> LogIn(LoginDTO loginDTO)
    {
        User? user = await _userManager.FindByNameAsync(loginDTO.UserName);

        if (user is null)
        {
            throw new InvalidOperationException("User not found");
        }

        SignInResult result = await _siginManager.CheckPasswordSignInAsync(user, loginDTO.Password, false);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException("User not found");
        }
        
        string token = await _tokenService.GenerateTokenAsync(user.Id);
        
        return token;
    }
}