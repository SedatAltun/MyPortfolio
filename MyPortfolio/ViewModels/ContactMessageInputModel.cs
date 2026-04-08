using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.ViewModels;

public class ContactMessageInputModel
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string MessageContent { get; set; } = string.Empty;
}
