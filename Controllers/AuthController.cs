using Microsoft.AspNetCore.Mvc;
using EMS.Data;
using EMS.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Controllers
{
    public class AuthController : Controller
    {
        private readonly AdoHelper _ado;

        public AuthController(AdoHelper ado)
        {
            _ado = ado;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectBasedOnRole();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var parameters = new[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            var dt = await _ado.ExecuteQueryAsync("sp_ValidateUser", parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, row["Username"].ToString()!),
                    new Claim(ClaimTypes.Role, row["Role"].ToString()!),
                    new Claim("FullName", row["FullName"].ToString()!)
                };

                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectBasedOnRole();
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectBasedOnRole()
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Dashboard", "Admin");
            if (User.IsInRole("HR")) return RedirectToAction("Dashboard", "HR");
            return RedirectToAction("Index", "Home");
        }
    }
}
