using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Sylenium.Api.Domain;

namespace Sylenium.Api.Data.Entities;

public enum CategoryType
{
    Income = 0,
    Expense = 1
}

[Index(nameof(TenantId), nameof(Name), IsUnique = true)]
public class Category
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid TenantId { get; set; } = Tenancy.Singleton;
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public CategoryType Type { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;
}