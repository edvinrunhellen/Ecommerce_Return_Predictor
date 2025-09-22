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
            // Visa ev. prediktionsresultat från TempData
            ViewBag.LastPrediction = TempData["PredictedReturn"] as string;
            ViewBag.LastPredictedOrderId = TempData["PredictedOrderId"] as string;
            return View(orders);
        }

        // POST: /Orders/UploadCsv  (redan från tidigare – behåll om du har den)
        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Ingen fil vald.");

            using var reader = new StreamReader(file.OpenReadStream());

            // 🔑 Konfiguration som ignorerar saknade kolumner/fält
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };

            using var csv = new CsvReader(reader, config);

            // Läser in till din Order-modell, Id ignoreras via [Ignore]
            var records = csv.GetRecords<Order>().ToList();

            _context.Orders.AddRange(records);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // POST: /Orders/Predict  (tar en specifik order och skickar features till Flask)
        [HttpPost]
        public async Task<IActionResult> Predict(int id)
        {
            var o = await _context.Orders.FindAsync(id);
            if (o == null) return NotFound();

            var payload = new PredictionInput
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
            };

            var response = await _http.PostAsJsonAsync("http://127.0.0.1:5010/predict", payload);
            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await response.Content.ReadFromJsonAsync<PredictionResponse>(options);

            var predicted = (result?.PredictedReturn ?? false);
            TempData["PredictedReturn"] = predicted ? "TRUE" : "FALSE";
            TempData["PredictedOrderId"] = o.Order_ID;

            return RedirectToAction(nameof(Index));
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
