using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models;

public class Profile
{
    public int ProfileId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(250)]
    public string HeroSubtitle { get; set; } = string.Empty;

    [StringLength(2000)]
    public string AboutDescription { get; set; } = string.Empty;

    [StringLength(150)]
    public string AboutSchool { get; set; } = string.Empty;

    [StringLength(250)]
    public string AboutImageText { get; set; } = string.Empty;

    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(150)]
    public string InstagramUrl { get; set; } = string.Empty;

    [StringLength(150)]
    public string LinkedInUrl { get; set; } = string.Empty;

    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [StringLength(150)]
    public string FooterText { get; set; } = string.Empty;
}
