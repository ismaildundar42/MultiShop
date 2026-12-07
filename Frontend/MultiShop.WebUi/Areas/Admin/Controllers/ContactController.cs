using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.UiDtos.CatalogDtos.ContactDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    [Route("/Admin/Contact")]
    public class ContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public ContactController(IHttpClientFactory clientFactory)
        {
            _httpClientFactory = clientFactory;
        }
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            ViewBag.v1 = "Anasayfa";
            ViewBag.v2 = "Mesajlar";
            ViewBag.v3 = "Gelen Mesaj Listesi";
            ViewBag.v0 = "Mesaj İşlemleri";

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7200/api/Contacts");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultContactDto>>(jsonData);
                return View(values);
            }

            return View();
        }
        [HttpGet]
        [Route("DeleteContact/{id}")]
        public async Task<IActionResult> DeleteContact(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7200/api/Contacts/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Contact", new { area = "Admin" });
            }
            return View();
        }
        [HttpGet]
        [Route("ChangeStatus/{id}")]
        public async Task<IActionResult> ChangeStatus(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var getResponse = await client.GetAsync("https://localhost:7200/api/Contacts/" + id);
            if (getResponse.IsSuccessStatusCode)
            {
                var jsonData = await getResponse.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateContactDto>(jsonData);
                if (values != null)
                {
                    values.IsRead = !values.IsRead;
                    var putJson = JsonConvert.SerializeObject(values);
                    var stringContent = new StringContent(putJson, Encoding.UTF8, "application/json");
                    await client.PutAsync("https://localhost:7200/api/Contacts/", stringContent);
                }
            }
            return RedirectToAction("Index", "Contact", new { area = "Admin" });
        }
    }
}
