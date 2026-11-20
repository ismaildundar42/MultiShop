using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.Controllers
{
    public class UiLayoutController : Controller
    {
        public IActionResult _UiLayout()
        {
            return View();
        }
    }
}
