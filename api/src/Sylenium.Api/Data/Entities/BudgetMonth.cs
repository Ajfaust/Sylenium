using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

[Index(nameof(TenantId), nameof(Year), nameof(Month))]
public class BudgetMonth
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [Required]
    [Range(1997, 9999)]
    public int Year { get; set; }
    
    [Required]
    [Range(1, 12)]
    public int Month { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}