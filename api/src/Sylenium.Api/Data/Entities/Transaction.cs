using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

[Index(nameof(TenantId), nameof(Timestamp))]
[Index(nameof(ExternalId))]
public class Transaction
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [MaxLength(100)]
    public string? ExternalId { get; set; }

    [Required]
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    
    [MaxLength(200)]
    public string? Description { get; set; }
}