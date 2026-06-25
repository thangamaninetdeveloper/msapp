using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Twilio.TwiML.Voice;
using Twilio.Types;
using web.Models;
using Client = Twilio.TwiML.Voice.Client;

namespace web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly string apigateway;
        public ProductsController(IConfiguration? config)
        {
            if(config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            apigateway = config["apigateway"] ??
                throw new InvalidOperationException("API Gateway configuraton is missng.");
        }
        //GET :productscontroller
        public async Task<ActionResult> Index()
        {
            try
            {
                List<Product> products = new List<Product>();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.GetAsync("products");
                if (response.IsSuccessStatusCode) //200
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<List<Product>>(jsonData)
                    ?? new List<Product>();
                    return View(products);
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


        //GET : ProductsController /Details/5
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                Product product = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.GetAsync("products/" + id);

                if(response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(product);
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


        //GET :ProductsController / Create
        public ActionResult Create()
        {
            return View();
        }

        //POST :ProductsController / Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> Create(Product product)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                string jsonData = JsonConvert.SerializeObject(product);
                StringContent content = new StringContent(jsonData , Encoding.UTF8,"application/json");

                HttpResponseMessage response = await client.PostAsync("products", content);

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



        //GET :ProductsController / Edit/5
        //public async Task<ActionResult>Edit(int id)
        //{
        //    try
        //    {
        //        Product product = new Product();
        //        HttpClient client = new HttpClient();
        //        client.BaseAddress = new Uri(apigateway);

        //        HttpResponseMessage response = await client.GetAsync("products/" + id);

        //        if(response.IsSuccessStatusCode)
        //        {
        //            string jsonData = await response.Content.ReadAsStringAsync();
        //            product = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
        //            return View(product);
        //        }
        //        else
        //        {
        //            return RedirectToAction("_500InternalServorError.", "Errors");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex);
        //        return RedirectToAction("_500InternalServorError.", "Errors");
        //    }
        //}


        //POST:ProductsController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<ActionResult> Edit(int id, Product product)
        //{
        //    try
        //    {
        //        HttpClient client = new HttpClient();
        //        client.BaseAddress = new Uri(apigateway);

        //        string jsonData = JsonConvert.SerializeObject(product);
        //        StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //        HttpResponseMessage response = await client.PutAsync("products/" + id, content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            return RedirectToAction("Index");
        //        }
        //        else
        //        {
        //            return RedirectToAction("_500InternalServorError.", "Errors");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex);
        //        return RedirectToAction("_500InternalServorError.", "Errors");
        //    }
        //}





        //GET :ProductsController / Delete/5       

        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                Product product = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);


                HttpResponseMessage response = await client.GetAsync("products/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(product);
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

                HttpResponseMessage response = await client.DeleteAsync("products/" + id);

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


        //GET:ProductsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                Product product = new Product();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                HttpResponseMessage response = await client.GetAsync("products/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<Product>(jsonData) ?? new Product();
                    return View(product);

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

        //POST:ProductsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Product product)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(apigateway);

                string jsonData = JsonConvert.SerializeObject(product);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");



                HttpResponseMessage response = await client.PutAsync("products/" + id, content);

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
















    }
}
