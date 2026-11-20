using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.ViewComponents.UiLayoutViewComponents
{
    public class _ScriptsUiLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
