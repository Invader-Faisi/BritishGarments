using BritishGarments.DataContext;
using BritishGarments.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BritishGarments.Controllers
{
    public class AdminController : Controller
    {
        private readonly DBContext db;
        public AdminController(DBContext _db) 
        {
            db = _db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Products()
        {
            IEnumerable<Product> products = db.Products.Include(x => x.Category).OrderByDescending(x => x.ProductId);
            return View(products);
        }

        public IActionResult Stocks()
        {
            IEnumerable<Stock> products = db.Stocks.Include(x => x.Product).ThenInclude(p => p.Category).OrderByDescending(x => x.ProductId);
            return View(products);
        }

        public IActionResult Vendors()
        {
            IEnumerable<Vendor> vendors = db.Vendors.OrderByDescending(x => x.VendorId);

            return View(vendors);
        }

        public IActionResult Invoices()
        {
            IEnumerable<Order> orders = db.Orders.Where(x => x.OrderStatus == "pending");

            return View(orders);
        }
        public IActionResult StockDetails()
        {
            var stock = db.Stocks.Include(x => x.Product).ThenInclude(p => p.Category).OrderByDescending(x => x.ProductId).ToList();
            return View(stock);
        }
        public IActionResult SaleDetails()
        {
            return View();
        }

        public IActionResult MaxSale()
        {
            return View();
        }

        public IActionResult LowStock()
        {
            IEnumerable<Stock> stock = db.Stocks
                .Include(x => x.Product)
                .ThenInclude(p => p.Category)
                .Where(x => x.Quantity <= 50)
                .OrderByDescending(x => x.ProductId);

            return View(stock);

        }

    }


}
