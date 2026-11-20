using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.ViewComponents.UiLayoutViewComponents
{
    public class _TopbarUiLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
