using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

public enum AccountType
{
    Asset,
    Liability,
    Equity,
    Income,
    Expense
}

[Index(nameof(TenantId), nameof(Name), IsUnique = true)]
[Index(nameof(TenantId), nameof(Type))]
public class Account
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public AccountType Type { get; set; }

    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Currency must be a 3-letter ISO code.")]
    public string Currency { get; set; } = "USD";

    [Required]
    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}