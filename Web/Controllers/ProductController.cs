using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Web.Models;

namespace Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly string ApiGateway;
        public ProductController(IConfiguration config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            ApiGateway = config["ApiGateway"] ?? throw new InvalidOperationException("Api Gateway Configuration is Missing.");
        }
        public async Task<ActionResult> Index()
        {
            try
            {
                List<Product> products = new List<Product>();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Product");

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<List<Product>>(jsonData) ?? new List<Product>();
                    return View(products);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        public async Task<ActionResult> Detail(int id)
        {
            try
            {
                Product products = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(products);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Product product)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                string jsonData = JsonConvert.SerializeObject(product);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "appliction/json");


                HttpResponseMessage response = await client.PostAsync("Product", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                Product products = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(products);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Product product)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                string jsonData = JsonConvert.SerializeObject(product);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "appliction/json");


                HttpResponseMessage response = await client.PutAsync("Product", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                Product products = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(products);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection collotion)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.DeleteAsync("Product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Error");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServerError", "Error");
            }
        }
    }
}
