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

        // (CSV-upload action kommer vi lägga till strax)
    }
}
