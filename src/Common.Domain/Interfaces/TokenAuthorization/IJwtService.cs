namespace Common.Domain.Interfaces.TokenAuthorization
{
    public interface IJwtService
    {
        string GenerateToken(string userName);
    }
}
