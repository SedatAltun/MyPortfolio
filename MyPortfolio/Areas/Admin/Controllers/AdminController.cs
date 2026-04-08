using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyPortfolio.Areas.Admin.ViewModels;
using MyPortfolio.Dal.Context;
using MyPortfolio.Models;

namespace MyPortfolio.Areas.Admin.Controllers;

[Area("Admin")]
public class AdminController : Controller
{
    private readonly MyPortfolioContext _context;
    private const string SessionKey = "AdminUserName";

    public AdminController(MyPortfolioContext context)
    {
        _context = context;
    }

    private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKey));

    private IActionResult RedirectLoginIfNeeded()
    {
        if (!IsAuthenticated())
            return RedirectToAction(nameof(Login));
        return null!;
    }

    private void LoadAdminIdentity()
    {
        ViewBag.AdminName = HttpContext.Session.GetString("AdminFullName") ?? "Admin";
        ViewBag.ActiveAction = ControllerContext.ActionDescriptor.ActionName;
    }

    private AdminHomeViewModel BuildAdminHomeViewModel()
    {
        return new AdminHomeViewModel
        {
            Dashboard = new AdminDashboardViewModel
            {
                SkillCount = _context.Skills.Count(),
                ProjectCount = _context.Projects.Count(),
                CategoryCount = _context.Categories.Count(),
                MessageCount = _context.Messages.Count(),
                UnreadMessageCount = _context.Messages.Count(x => !x.IsRead),
                LatestMessages = _context.Messages.OrderByDescending(x => x.SendDate).Take(8).ToList()
            },
            Profile = _context.Profiles.FirstOrDefault(x => x.ProfileId == 1),
            Skills = _context.Skills.OrderBy(x => x.DisplayOrder).ToList(),
            Categories = _context.Categories.OrderBy(x => x.Name).ToList(),
            Projects = _context.Projects.Include(x => x.Category).OrderByDescending(x => x.ProjectId).ToList(),
            Messages = _context.Messages.OrderByDescending(x => x.SendDate).ToList()
        };
    }

    public IActionResult Index()
    {
        if (IsAuthenticated()) return RedirectToAction(nameof(Dashboard));
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsAuthenticated()) return RedirectToAction(nameof(Dashboard));
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = _context.AdminUsers.FirstOrDefault(x => x.UserName == model.UserName && x.Password == model.Password);
        if (user == null)
        {
            ViewBag.LoginError = "Kullanıcı adı veya şifre hatalı.";
            return View(model);
        }

        HttpContext.Session.SetString(SessionKey, user.UserName);
        HttpContext.Session.SetString("AdminFullName", user.FullName);
        return RedirectToAction(nameof(Dashboard));
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Dashboard()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        return View(BuildAdminHomeViewModel());
    }

    public IActionResult Profile()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        return View(BuildAdminHomeViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateProfile(Profile model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;

        var value = _context.Profiles.FirstOrDefault(x => x.ProfileId == model.ProfileId);
        if (value == null) return NotFound();

        value.FullName = model.FullName;
        value.Title = model.Title;
        value.HeroSubtitle = model.HeroSubtitle;
        value.AboutDescription = model.AboutDescription;
        value.AboutSchool = model.AboutSchool;
        value.AboutImageText = model.AboutImageText;
        value.Email = model.Email;
        value.InstagramUrl = model.InstagramUrl;
        value.LinkedInUrl = model.LinkedInUrl;
        value.Location = model.Location;
        value.FooterText = model.FooterText;

        _context.SaveChanges();
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult Skills()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        return View(BuildAdminHomeViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateSkill(Skill model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        if (!ModelState.IsValid) return RedirectToAction(nameof(Skills));
        _context.Skills.Add(model);
        _context.SaveChanges();
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateSkill(Skill model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Skills.Find(model.SkillId);
        if (value == null) return NotFound();
        value.Name = model.Name;
        value.DisplayOrder = model.DisplayOrder;
        value.IsActive = model.IsActive;
        _context.SaveChanges();
        return RedirectToAction(nameof(Skills));
    }

    public IActionResult DeleteSkill(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Skills.Find(id);
        if (value != null)
        {
            _context.Skills.Remove(value);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Skills));
    }

    public IActionResult Categories()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        return View(BuildAdminHomeViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateCategory(Category model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        if (!ModelState.IsValid) return RedirectToAction(nameof(Categories));
        _context.Categories.Add(model);
        _context.SaveChanges();
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCategory(Category model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Categories.Find(model.CategoryId);
        if (value == null) return NotFound();
        value.Name = model.Name;
        value.Slug = model.Slug;
        value.IsActive = model.IsActive;
        _context.SaveChanges();
        return RedirectToAction(nameof(Categories));
    }

    public IActionResult DeleteCategory(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Categories.Find(id);
        if (value != null)
        {
            _context.Categories.Remove(value);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Categories));
    }

    public IActionResult Projects()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        ViewBag.CategoryList = new SelectList(_context.Categories.ToList(), "CategoryId", "Name");
        return View(BuildAdminHomeViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateProject(Project model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        if (!ModelState.IsValid) return RedirectToAction(nameof(Projects));
        _context.Projects.Add(model);
        _context.SaveChanges();
        return RedirectToAction(nameof(Projects));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateProject(Project model)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Projects.Find(model.ProjectId);
        if (value == null) return NotFound();
        value.Title = model.Title;
        value.Description = model.Description;
        value.CardLabel = model.CardLabel;
        value.ImageUrl = model.ImageUrl;
        value.ProjectUrl = model.ProjectUrl;
        value.CategoryId = model.CategoryId;
        value.IsActive = model.IsActive;
        _context.SaveChanges();
        return RedirectToAction(nameof(Projects));
    }

    public IActionResult DeleteProject(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Projects.Find(id);
        if (value != null)
        {
            _context.Projects.Remove(value);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Projects));
    }

    public IActionResult Messages()
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        return View(BuildAdminHomeViewModel());
    }

    public IActionResult MessageDetail(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        LoadAdminIdentity();
        var message = _context.Messages.FirstOrDefault(x => x.MessageId == id);
        if (message == null) return NotFound();
        if (!message.IsRead)
        {
            message.IsRead = true;
            _context.SaveChanges();
        }
        return View(message);
    }

    public IActionResult ToggleMessageRead(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Messages.Find(id);
        if (value != null)
        {
            value.IsRead = !value.IsRead;
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Messages));
    }

    public IActionResult DeleteMessage(int id)
    {
        var gate = RedirectLoginIfNeeded();
        if (gate != null) return gate;
        var value = _context.Messages.Find(id);
        if (value != null)
        {
            _context.Messages.Remove(value);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Messages));
    }
}
