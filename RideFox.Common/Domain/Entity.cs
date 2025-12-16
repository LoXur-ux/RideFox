using System.ComponentModel.DataAnnotations;

namespace RideFox.Common.Domain;

public abstract class Entity
{
    [Key]
    public Guid Id { get; set; }
}
