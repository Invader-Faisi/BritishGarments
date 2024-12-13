using BritishGarments.DataContext;
using BritishGarments.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BritishGarments.Controllers
{
    public class ProductController : Controller
    {

        private readonly DBContext db;

        public ProductController(DBContext _db)
        {
            db = _db;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Insert(string productName, int categoryId, string description, int price,IFormFile productImage)
        {
            if (productImage != null && productImage.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await productImage.CopyToAsync(memoryStream);
                    byte[] product_Image = memoryStream.ToArray();

                    Product product = new() {
                             Name = productName,
                             CategoryId = categoryId,
                             Description = description,
                             Price = price,
                             ProductImage = product_Image
                        };

                    if (ModelState.IsValid)
                    {
                        db.Products.Add(product);
                        int result = db.SaveChanges();

                        if (result > 0)
                        {
                            Stock stock = new()
                            {
                                ProductId = product.ProductId,
                                Quantity = 0,
                                AddedBy = int.Parse(HttpContext.Session.GetString("user_id") ?? "0")
                            };

                            db.Stocks.Add(stock);
                            int _result = await db.SaveChangesAsync();
                            if(_result > 0)
                            {
                                TempData["message"] = "Product Added Successfully";
                            }                          

                        }
                        else
                        {
                            TempData["error"] = "Something went wrong with Database";
                        }
                    }
                }
            }
            else
            {
                TempData["error"] = "Something went wrong with Image File";
            }
            return RedirectToAction("Products", "Admin");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
                TempData["message"] = "Product Deleted Successfully";
            }
            return RedirectToAction("Products", "Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStock(int ProductId, int StockQuantity)
        {
            var stock = db.Stocks.FirstOrDefault(s => s.ProductId == ProductId);
            if (stock != null)
            {
                stock.Quantity = StockQuantity;
                int result = db.SaveChanges();
                if (result > 0)
                {
                    TempData["message"] = "Stock of product added Successfully";
                }
                else
                {
                    TempData["error"] = "Something went wrong with Database";
                }
            }
            return RedirectToAction("Stocks", "Admin");
        }
    } 
}
