using ECommerce.Api.Entities;

namespace ECommerce.Api.Security;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(User user);
}