using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models;

public class Message
{
    public int MessageId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(3000)]
    public string MessageContent { get; set; } = string.Empty;

    public DateTime SendDate { get; set; } = DateTime.Now;

    public bool IsRead { get; set; } = false;
}
