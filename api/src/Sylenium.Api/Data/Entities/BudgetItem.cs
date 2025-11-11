using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

[Index(nameof(TenantId), nameof(BudgetMonthId), nameof(CategoryId), IsUnique = true)]
public class BudgetItem
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [Required]
    public Guid BudgetMonthId { get; set; }
    public BudgetMonth BudgetMonth { get; set; } = null!;
    
    [Required]
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    [Required]
    [Precision(18,2)]
    public decimal Amount { get; set; }
}