namespace ClassV_2627.Interfaces;

public interface ITokenService
{
    public Task<string> GenerateTokenAsync(int userId);
}