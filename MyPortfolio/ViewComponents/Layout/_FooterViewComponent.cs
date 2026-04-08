using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Dal.Context;

namespace MyPortfolio.ViewComponents.Layout;

public class _FooterViewComponent : ViewComponent
{
    private readonly MyPortfolioContext _context;

    public _FooterViewComponent(MyPortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var profile = _context.Profiles.FirstOrDefault(x => x.ProfileId == 1);
        return View(profile);
    }
}
