namespace ClassV_2627.DomainModel.DTOs.AuthenticationDTOs;

public class RegisterDTO : LoginDTO
{
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
}