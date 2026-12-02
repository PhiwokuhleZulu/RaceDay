using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using System.Text;
using System.Text.Json;

namespace RaceDay.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/auth/login", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();
                var result = JsonSerializer.Deserialize<AuthResponseDto>(responseStream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null)
                {
                    // Fallbacks for session values
                    var userRole = result.Role ?? string.Empty;
                    var fullName = $"{result.FirstName} {result.LastName}".Trim();

                    // Saving users state in session
                    HttpContext.Session.SetInt32("UserID", result.UserID);
                    HttpContext.Session.SetString("UserName", string.IsNullOrWhiteSpace(fullName) ? result.Email : fullName);
                    HttpContext.Session.SetString("UserEmail", result.Email ?? string.Empty);
                    HttpContext.Session.SetString("UserRole", userRole);

                    // Redirect based on role
                    if (string.Equals(userRole, "Organiser", StringComparison.OrdinalIgnoreCase))
                    {
                        return RedirectToAction("Dashboard", "Organiser");
                    } 
                    else
                    {
                        return RedirectToAction("Index", "Participant");
                    }
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/auth/register", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }
            ModelState.AddModelError(string.Empty, "Registration failed an account with this email may already exist.");
            return View(model);
        }

        // GET: /Account/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        
    }
}
