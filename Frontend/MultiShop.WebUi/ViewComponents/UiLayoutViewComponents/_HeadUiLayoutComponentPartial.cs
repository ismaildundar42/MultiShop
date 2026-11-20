using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.ViewComponents.UiLayoutViewComponents
{
    public class _HeadUiLayoutComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
