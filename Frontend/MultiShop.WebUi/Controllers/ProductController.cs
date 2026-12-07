using Microsoft.AspNetCore.Mvc;
using MultiShop.UiDtos.CommentDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUi.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult ProductList(string id)
        {
            ViewBag.ID = id;
            return View();
        }
        public async Task<IActionResult> ProductDetail(string id)
        {
            ViewBag.ID = id;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7069/api/Comments/CommentListByProductId?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultUserCommentDto>>(jsonData);
                ViewBag.CommentCount = values?.Count ?? 0;
            }
            else
            {
                ViewBag.CommentCount = 0;
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddComment(CreateUserCommentDto createUserCommentDto)
        {
            createUserCommentDto.ImageUrl = "avatar";
            createUserCommentDto.CreatedDate = DateTime.Now;
            createUserCommentDto.Status = true;

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createUserCommentDto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:7069/api/Comments", stringContent);

            return RedirectToAction("ProductDetail", "Product", new { id = createUserCommentDto.ProductId });
        }
    }
}
