using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public List<Project> Projects { get; set; } = new();
}
