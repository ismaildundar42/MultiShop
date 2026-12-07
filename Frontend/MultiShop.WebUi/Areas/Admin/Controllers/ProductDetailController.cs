using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.UiDtos.CatalogDtos.ProductDetailDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    [Route("Admin/ProductDetail")]
    public class ProductDetailController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public ProductDetailController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [Route("UpdateProductDetail/{id}")]
        [HttpGet]
        public async Task<IActionResult> UpdateProductDetail(string id)
        {
            ViewBag.v1 = "Ana Sayfa";
            ViewBag.v2 = "Ürünler";
            ViewBag.v3 = "Ürün Açıklama ve Bilgi Güncelleme Sayfası";
            ViewBag.v0 = "Ürün İşlemleri";
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7200/api/ProductDetails/GetProductDetailByProductId?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateProductDetailDto>(jsonData);
                if (values != null)
                {
                    return View(values);
                }
            }
            return View(new UpdateProductDetailDto { ProductId = id });
        }
        [Route("UpdateProductDetail/{id}")]
        [HttpPost]
        public async Task<IActionResult> UpdateProductDetail(UpdateProductDetailDto updateProductDetailDto)
        {
            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage responseMessage;
            if (string.IsNullOrEmpty(updateProductDetailDto.ProductDetailId))
            {
                var createDto = new CreateProductDetailDto
                {
                    ProductDescription = updateProductDetailDto.ProductDescription,
                    ProductInfo = updateProductDetailDto.ProductInfo,
                    ProductId = updateProductDetailDto.ProductId
                };
                var jsonData = JsonConvert.SerializeObject(createDto);
                StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                responseMessage = await client.PostAsync("https://localhost:7200/api/ProductDetails", stringContent);
            }
            else
            {
                var jsonData = JsonConvert.SerializeObject(updateProductDetailDto);
                StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                responseMessage = await client.PutAsync("https://localhost:7200/api/ProductDetails/", stringContent);
            }
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ProductListWithCategory", "Product", new { area = "Admin" });
            }
            return View(updateProductDetailDto);
        }
    }
}
