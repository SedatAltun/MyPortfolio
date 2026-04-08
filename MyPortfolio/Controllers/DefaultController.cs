using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolio.Dal.Context;
using MyPortfolio.Models;
using MyPortfolio.ViewModels;

namespace MyPortfolio.Controllers;

public class DefaultController : Controller
{
    private readonly MyPortfolioContext _context;

    public DefaultController(MyPortfolioContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomePageViewModel
        {
            Profile = await _context.Profiles.FirstOrDefaultAsync(x => x.ProfileId == 1),
            Skills = await _context.Skills.Where(x => x.IsActive).OrderBy(x => x.DisplayOrder).ToListAsync(),
            Categories = await _context.Categories.Where(x => x.IsActive).ToListAsync(),
            Projects = await _context.Projects.Include(x => x.Category).Where(x => x.IsActive).ToListAsync(),
            ContactMessage = new ContactMessageInputModel()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendMessage(HomePageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Profile = await _context.Profiles.FirstOrDefaultAsync(x => x.ProfileId == 1);
            model.Skills = await _context.Skills.Where(x => x.IsActive).OrderBy(x => x.DisplayOrder).ToListAsync();
            model.Categories = await _context.Categories.Where(x => x.IsActive).ToListAsync();
            model.Projects = await _context.Projects.Include(x => x.Category).Where(x => x.IsActive).ToListAsync();
            TempData["MessageError"] = "Lütfen form alanlarını doğru doldurun.";
            return View("Index", model);
        }

        _context.Messages.Add(new Message
        {
            Name = model.ContactMessage.Name,
            Email = model.ContactMessage.Email,
            Subject = model.ContactMessage.Subject,
            MessageContent = model.ContactMessage.MessageContent,
            SendDate = DateTime.Now,
            IsRead = false
        });

        await _context.SaveChangesAsync();
        TempData["MessageSuccess"] = "Mesajınız başarıyla gönderildi.";
        return RedirectToAction(nameof(Index));
    }
}
