using RideFox.Common.Authtorization.Models;

namespace RideFox.Common.Authtorization.Interfaces;

public interface ITokenCreator
{
    string Create(TokenOptions options);
}
