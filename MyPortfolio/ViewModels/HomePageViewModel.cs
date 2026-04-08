using MyPortfolio.Models;

namespace MyPortfolio.ViewModels;

public class HomePageViewModel
{
    public Profile? Profile { get; set; }
    public List<Skill> Skills { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public ContactMessageInputModel ContactMessage { get; set; } = new();
}
