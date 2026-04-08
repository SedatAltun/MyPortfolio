using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models;

public class AdminUser
{
    public int AdminUserId { get; set; }

    [Required, StringLength(50)]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;
}
