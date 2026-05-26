using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Web.Models;

namespace Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly string ApiGateway;
        public OrderController(IConfiguration config)
        {
            if (config == null)

            {
                throw new ArgumentNullException(nameof(config));
            }
            ApiGateway = config["ApiGateway"] ??
            throw new InvalidOperationException("Api Gateway Configuration is Missing.");
        }
        public async Task<ActionResult> Index()
        {
            try
            {
                List<Order> products = new List<Order>();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Order");

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<List<Order>>(jsonData) ?? new List<Order>();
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
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Order/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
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
        public async Task<ActionResult> Create(Order Order)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                string jsonData = JsonConvert.SerializeObject(Order);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "appliction/json");


                HttpResponseMessage response = await client.PostAsync("Order", content);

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
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Product/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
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
        public async Task<ActionResult> Edit(Order order)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                string jsonData = JsonConvert.SerializeObject(order);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "appliction/json");


                HttpResponseMessage response = await client.PutAsync("Order", content);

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
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(ApiGateway);

                HttpResponseMessage response = await client.GetAsync("Order/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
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

                HttpResponseMessage response = await client.DeleteAsync("Order/" + id);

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
