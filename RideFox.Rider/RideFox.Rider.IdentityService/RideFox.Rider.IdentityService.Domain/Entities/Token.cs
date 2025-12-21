using RideFox.Common.Common.Domain;

namespace RideFox.Rider.IdentityService.Domain.Entities;

public class Token : Entity
{
    /// <summary>
    /// Токен.
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// Краткое описание токена.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Кому принадлежит токен.
    /// </summary>
    public Guid Subject { get; set; }

    /// <summary>
    /// Кому принадлежит токен.
    /// </summary>
    public virtual User SubjectUser { get; set; } = null!;

    /// <summary>
    /// Издатель токена.
    /// </summary>
    public string Issuer { get; set; } = null!;

    /// <summary>
    /// Для каких сервисов предназначен токен.
    /// </summary>
    public string Audience { get; set; } = null!;

    /// <summary>
    /// Дата протухания токена.
    /// </summary>
    public DateTime Expiration { get; set; }

    /// <summary>
    /// Дата выпуска токена.
    /// </summary>
    public DateTime IssuedAt { get; set; }
}
