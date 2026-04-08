using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents.Layout;

public class _NavbarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
