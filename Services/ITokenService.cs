
using MotoPartsAPI.Models;

namespace MotoPartsAPI.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
