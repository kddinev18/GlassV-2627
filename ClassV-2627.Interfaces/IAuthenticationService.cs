using ClassV_2627.DomainModel.DTOs.AuthenticationDTOs;

namespace ClassV_2627.Interfaces;

public interface IAuthenticationService
{
    public Task Register(RegisterDTO registerDTO);
    public Task<string> LogIn(LoginDTO registerDTO);

}