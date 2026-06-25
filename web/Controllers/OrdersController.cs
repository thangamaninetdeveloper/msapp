using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Twilio.Http;
using Twilio.Rest.Trunking.V1;
using web.Models;
using HttpClient = System.Net.Http.HttpClient;

namespace web.Controllers
{
    public class OrdersController : Controller
    {

        private readonly string apigateway;

        public OrdersController(IConfiguration? config)
        {
            if(config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            apigateway = config["apigateway"] ?? throw new InvalidOperationException("API GAteway configuration is missing.");
        }
        public async Task <ActionResult> Index()
        {
            try
            {
                List<Order> orders = new List<Order>();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);       

                HttpResponseMessage response = await client.GetAsync("orders");

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    orders = JsonConvert.DeserializeObject<List<Order>>(jsonData) ?? new List<Order>();
                    return View(orders);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Errors");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }          
            
        } 

        //GET : OrdersController/Details/5
        public async Task<ActionResult>Details(int id)
        {
            try
            {
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.GetAsync("orders/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Errors");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }
        }


        //GET:OrdersCOntroller / Create
        public ActionResult Create()
        {
            return View();
        }
        //POST:OrdersCOntroller / Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Order order)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                string jsonData = JsonConvert.SerializeObject(order);
                StringContent content = new StringContent(jsonData,Encoding.UTF8,"application/json");

                HttpResponseMessage respons = await client.PostAsync("orders", content);

                if (respons.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Errors");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }
        }

        //GET:OrdersController/Edit/5
        public async Task<ActionResult>Edit(int id)
        {
            try
            {
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.GetAsync("orders/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData=await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
                    
                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Errors");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }

        }

        //POST:OrdersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id , Order order)
        {
            try
            {
                
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                string jsonData = JsonConvert.SerializeObject(order);
                StringContent content = new StringContent(jsonData ,Encoding.UTF8,"application/json");



                HttpResponseMessage response = await client.PutAsync("orders/" + id , content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");

                }
                else
                {
                    return RedirectToAction("_500InternalServerError", "Errors");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }

        }


        //GET :ProductsController / Delete/5       

        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                Order order = new Order();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);


                HttpResponseMessage response = await client.GetAsync("orders/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    order = JsonConvert.DeserializeObject<Order>(jsonData) ?? new Order();
                    return View(order);
                }
                else
                {
                    return RedirectToAction("_500InternalServorError.", "Errors");
                }



            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }
        }

        //POST :ProductsController / Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.DeleteAsync("orders/" + id);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("_500InternalServorError.", "Errors");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("_500InternalServorError.", "Errors");
            }
        }


    }
}
