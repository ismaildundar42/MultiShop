using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUi.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult ProductList(string id)
        {
            ViewBag.ID = id;
            return View();
        }
        public IActionResult ProductDetail(string id)
        {
            ViewBag.ID = id;
            return View();
        }
    }
}
