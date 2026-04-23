using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;

namespace billingapp.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {

            // Read the cookie by its key
            string token = Request.Cookies["token"];
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(String email, String password)
        {
            TempData["message"] = "Login failed";
            TempData["alert"] = "failed";
            if (email == "mdrehan4all@gmail.com" && password == "abcd")
            {
                TempData["message"] = "Login success";
                TempData["alert"] = "success";

                // 1. Create cookie options
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(7), // How long the cookie will live
                    HttpOnly = true,                   // Prevents XSS attacks (inaccessible to JavaScript)
                    Secure = true,                     // Ensures cookie is only sent over HTTPS
                    SameSite = SameSiteMode.Strict,    // Prevents CSRF attacks
                    IsEssential = true                 // Bypasses GDPR cookie consent if strictly necessary
                };

                // 2. Set the cookie
                Response.Cookies.Append("token", "abcdxyz", options);

                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signup(String name, String email, String password)
        {
            TempData["message"] = "Signup success";
            TempData["alert"] = "success";
            return View();
        }

        public IActionResult Logout()
        {
            // Delete the cookie by its key
            Response.Cookies.Delete("token");

            return RedirectToAction("Login", "User");
        }
    }
}
