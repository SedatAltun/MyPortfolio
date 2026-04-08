using MyPortfolio.Models;

namespace MyPortfolio.Areas.Admin.ViewModels;

public class AdminDashboardViewModel
{
    public int SkillCount { get; set; }
    public int ProjectCount { get; set; }
    public int CategoryCount { get; set; }
    public int MessageCount { get; set; }
    public int UnreadMessageCount { get; set; }
    public List<Message> LatestMessages { get; set; } = new();
}
