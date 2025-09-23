using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using CsvHelper;
using Microsoft.AspNetCore.Mvc;
using EcomReturnPredictor.Data;
using EcomReturnPredictor.Models;
using System.Net.Http.Json;
using CsvHelper.Configuration;

namespace EcomReturnPredictor.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _http;

        public OrdersController(AppDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _http = httpClientFactory.CreateClient();
        }

        // GET: /Orders
        public IActionResult Index()
        {
            var orders = _context.Orders.ToList();

            ViewBag.LastPrediction = TempData["PredictedReturn"] as string;
            ViewBag.LastPredictedOrderId = TempData["PredictedOrderId"] as string;
            return View(orders);
        }

        // POST: /Orders/UploadCsv  
        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Ingen fil vald.");

            using var reader = new StreamReader(file.OpenReadStream());
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };
            using var csv = new CsvReader(reader, config);

            // 1) Läs in filen och spara i databasen
            var records = csv.GetRecords<Order>().ToList();
            _context.Orders.AddRange(records);
            await _context.SaveChangesAsync();

            // 2) Bygg en lista av features som modellen förväntar sig
            var payload = records.Select(o => new
            {
                Product_Category = o.Product_Category ?? "",
                Product_Price = (double)o.Product_Price,
                Order_Quantity = o.Order_Quantity,
                User_Age = o.User_Age,
                User_Gender = o.User_Gender ?? "",
                User_Location = o.User_Location ?? "",
                Payment_Method = o.Payment_Method ?? "",
                Shipping_Method = o.Shipping_Method ?? "",
                Discount_Applied = (double)o.Discount_Applied
            });

            // 3) Skicka hela listan till Flask 
            var response = await _http.PostAsJsonAsync("http://127.0.0.1:5010/predict-batch", payload);
            response.EnsureSuccessStatusCode();

            var predictions = await response.Content.ReadFromJsonAsync<List<int>>();

            // 4) Lägg in prediktionerna i ViewBag (eller spara i DB om du vill)
            ViewBag.BatchPredictions = records.Zip(predictions,
                (order, pred) => new { order.Order_ID, Predicted = pred == 1 }).ToList();

            // Visa resultat direkt i en vy
            return View("BatchPrediction");
        }

        [HttpPost]
        public async Task<IActionResult> PredictAll()
        {
            var allOrders = _context.Orders.ToList();

            // Skapa lista av features som modellen förväntar sig
            var records = allOrders.Select(o => new
            {
                Product_Category = o.Product_Category ?? "",
                Product_Price = (double)o.Product_Price,
                Order_Quantity = o.Order_Quantity,
                User_Age = o.User_Age,
                User_Gender = o.User_Gender ?? "",
                User_Location = o.User_Location ?? "",
                Payment_Method = o.Payment_Method ?? "",
                Shipping_Method = o.Shipping_Method ?? "",
                Discount_Applied = (double)o.Discount_Applied
            });

            var response = await _http.PostAsJsonAsync("http://127.0.0.1:5010/predict-batch", records);
            response.EnsureSuccessStatusCode();

            var predictions = await response.Content.ReadFromJsonAsync<List<int>>();

            // Lägg prediktionerna i ViewBag tillsammans med Order_ID
            ViewBag.BatchPredictions = allOrders.Zip(predictions, (order, pred) =>
                new { order.Order_ID, Predicted = pred == 1 }).ToList();

            return View("BatchPrediction");
        }


        // DTO som matchar ML-modellens features (EXAKT samma namn)
        private class PredictionInput
        {
            public string Product_Category { get; set; } = "";
            public double Product_Price { get; set; }
            public int Order_Quantity { get; set; }
            public int User_Age { get; set; }
            public string User_Gender { get; set; } = "";
            public string User_Location { get; set; } = "";
            public string Payment_Method { get; set; } = "";
            public string Shipping_Method { get; set; } = "";
            public double Discount_Applied { get; set; }
        }

        private class PredictionResponse
        {
            [JsonPropertyName("predicted_return")]
            public bool PredictedReturn { get; set; }
        }
    }
}
