using MyPortfolio.Models;

namespace MyPortfolio.Areas.Admin.ViewModels;

public class AdminHomeViewModel
{
    public AdminDashboardViewModel Dashboard { get; set; } = new();
    public Profile? Profile { get; set; }
    public List<Skill> Skills { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<Message> Messages { get; set; } = new();
}
