using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models;

public class Skill
{
    public int SkillId { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
