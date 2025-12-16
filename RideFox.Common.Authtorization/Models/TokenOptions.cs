namespace RideFox.Common.Authtorization.Models;

public record TokenOptions(
    string Subject,
    string Issuer,
    string Audience,
    DateTime Expiration,
    DateTime IssuedAt);