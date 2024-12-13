using BritishGarments.DataContext;
using BritishGarments.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace BritishGarments.Controllers
{
    public class UserController : Controller
    {
        private readonly DBContext db;

        public UserController(DBContext _db)
        {
            db = _db;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if(ModelState.IsValid)
            {
                db.Users.Add(user);
                int result = db.SaveChanges();

                if(result > 0)
                {
                    TempData["message"] = "Registered Successfully \n Proceed to login";
                }
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(IFormCollection form)
        {
            string email = form["email"].ToString();
            string password = form["password"].ToString();

            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) 
            {
                TempData["error"] = "Email or Password is empty!!!";
                return RedirectToAction("Index");
            }
            var user = db.Users.SingleOrDefault(x => x.UserEmail == email && x.UserPassword == password);
            if(user == null)
            {
                TempData["error"] = "Invalid Credential!!!";
                return RedirectToAction("Index");
            }
            else
            {
                string username = user.UserName.ToString();
                string userid = user.UserId.ToString();
                bool usertype = user.UserType;

                SetSession("user_id", userid);
                SetSession("user_name", username);
                SetSession("user_email", email);
                TempData["message"] = "Welcome Mr/Mrs" + username;

                if (usertype)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Index", "Admin");
                }                
            }            
            

        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            foreach (var cookie in Request.Cookies.Keys)

            {
                if (cookie == ".AspNetCore.Session")
                    Response.Cookies.Delete(cookie);
            }

            return RedirectToAction("Index", "User");
        }


        public void SetSession(string key, string value)
        {
            if(!string.IsNullOrEmpty (key) && !string.IsNullOrEmpty(value))
            {
                HttpContext.Session.SetString(key, value);
            }
        }
    }
}
