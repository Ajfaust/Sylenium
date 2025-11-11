using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

[Index(nameof(AccountId))]
[Index(nameof(TransactionId))]
public class Entry
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [Required]
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;
    
    [Required]
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;

    [Required]
    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Currency must be a 3-letter ISO code.")]
    public string Currency { get; set; } = "USD";
    
    [Required]
    [Precision(18,2)]
    public decimal Amount { get; set; }
}