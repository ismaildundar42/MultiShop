using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.ViewComponents.UiLayoutViewComponents
{
    public class _NavbarUiLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
