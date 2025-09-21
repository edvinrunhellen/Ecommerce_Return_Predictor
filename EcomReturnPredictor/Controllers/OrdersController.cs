using System.Globalization;
using CsvHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EcomReturnPredictor.Data;
using EcomReturnPredictor.Models;

namespace EcomReturnPredictor.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Orders
        public IActionResult Index()
        {
            var orders = _context.Orders.ToList();
            return View(orders);
        }

        // POST: /Orders/UploadCsv
        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Ingen fil vald.");

            using var reader = new StreamReader(file.OpenReadStream());
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var records = csv.GetRecords<OrderCsvRow>().ToList();

            // Mappa till Order-modellen
            var orders = records.Select(r => new Order
            {
                OrderNumber = r.OrderNumber,
                CustomerEmail = r.CustomerEmail,
                Product = r.Product,
                Price = r.Price,
                PredictedReturn = null
            }).ToList();

            _context.Orders.AddRange(orders);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }

    // Hjälpklass som matchar kolumnerna i din CSV
    public class OrderCsvRow
    {
        public string OrderNumber { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string Product { get; set; } = "";
        public decimal Price { get; set; }
    }
}
