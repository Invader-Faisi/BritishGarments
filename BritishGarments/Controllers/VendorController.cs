using BritishGarments.DataContext;
using BritishGarments.Models;
using Microsoft.AspNetCore.Mvc;

namespace BritishGarments.Controllers
{
    public class VendorController : Controller
    {

        private readonly DBContext db;

        public VendorController(DBContext _db)
        {
            db = _db;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Insert(IFormCollection form)
        {
            Vendor vendor = new()
            {
                VendorName = form["vendorName"].ToString(),
                VendorProduct = form["vendorProduct"].ToString(),
                ContactNumber = form["vendorContact"].ToString(),
                Address = form["vendorAddress"].ToString(),
            };

            if(ModelState.IsValid)
            {
                db.Vendors.Add(vendor);
                int result = db.SaveChanges();

                if(result > 0)
                {
                    TempData["message"] = "Vendor Added Successfully";
                }
                else
                {
                    TempData["error"] = "Something went wrong with database";
                }
            }
            else
            {
                TempData["error"] = "All Fields are required";
            }
            return RedirectToAction("Vendors", "Admin");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var vendor = db.Vendors.Find(id);
            if (vendor != null)
            {
                db.Vendors.Remove(vendor);
                db.SaveChanges();
                TempData["message"] = "Vendor Deleted Successfully";
            }
            return RedirectToAction("Vendors", "Admin");
        }
    }
}
