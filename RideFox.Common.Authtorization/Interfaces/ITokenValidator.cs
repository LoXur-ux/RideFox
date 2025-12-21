using CSharpFunctionalExtensions;
using RideFox.Common.Authtorization.Models;
using RideFox.Common.Common.Feature;

namespace RideFox.Common.Authtorization.Interfaces;

public interface ITokenValidator
{
    UnitResult<Error> Validate(string token);
    UnitResult<Error> Validate(string token, TokenOptions tokenOptions);
    Result<TokenOptions, Error> GetTokenOptions(string token);
}
