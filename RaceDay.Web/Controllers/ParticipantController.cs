using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RaceDay.Web.Controllers
{
    public class ParticipantController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ParticipantController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        private int? GetUserId() => HttpContext.Session.GetInt32("UserID");
        private string? GetUserRole() => HttpContext.Session.GetString("UserRole");


        private bool IsParticipant()
        {
            var role = GetUserRole();
            return !string.IsNullOrEmpty(role) && role.Equals("Participant", StringComparison.OrdinalIgnoreCase);
        }


        // GET: /Participant/Index (For browsing events)
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, string eventType = "all")
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync("api/events");

            var eventsList = new List<EventViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                eventsList = JsonSerializer.Deserialize<List<EventViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            // Applying the filtering 
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                eventsList = eventsList.Where(e => e.EventName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || e.Location.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.Equals(eventType, "all", StringComparison.OrdinalIgnoreCase))
            {
                eventsList = eventsList.Where(e => string.Equals(e.EventType, eventType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var viewModel = new ParticipantEventDiscoveryViewModel
            {
                Events = eventsList,
                SearchTerm = searchTerm,
                SelectedEventType = eventType
            };

            return View(viewModel);
        }


        // GET: /Participant/Details/S
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/events/{id}");

            if (!response.IsSuccessStatusCode) return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var eventModel = JsonSerializer.Deserialize<EventViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(eventModel);
        }


        // POST: /Participant/Enrol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enrol(int eventId, int categoryId)
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var payload = new CreateEnrolmentRequestDto
            {
                UserID = userId.Value,
                EventID = eventId,
                CategoryID = categoryId
            };

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/enrollments", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Successfully enroled in the event!";
                return RedirectToAction("MyEnrolments");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                TempData["ErrorMessage"] = "You are already enroled in this event.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to enrol in event.";
            }

            return RedirectToAction("Details", new { id = eventId });
        }


        // GET: /Participant/MyEnrolments
        [HttpGet]
        public async Task<IActionResult> MyEnrolments()
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/enrollments/my/{userId}");

            var list = new List<EnrolmentViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<EnrolmentViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            return View(list);
        }


        // GET: /Participant/MyResults
        [HttpGet]
        public async Task<IActionResult> MyResults()
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/results/my/{userId}");

            var resultsList = new List<ParticipantResultViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                resultsList = JsonSerializer.Deserialize<List<ParticipantResultViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            return View(resultsList);
        }


        // GET: /Participant/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/auth/profile/{userId}");

            var profile = new ParticipantProfileViewModel
            {
                UserID = GetUserId() ?? 0,
                FirstName = HttpContext.Session.GetString("UserName")?.Split(' ').FirstOrDefault() ?? "",
                LastName = HttpContext.Session.GetString("UserName")?.Split(' ').LastOrDefault() ?? "",
                Email = HttpContext.Session.GetString("UserEmail") ?? "",
                Role = GetUserRole() ?? "Participant"
            };

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var userData = JsonSerializer.Deserialize<ParticipantProfileViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (userData != null)
                {
                    profile.FirstName = userData.FirstName;
                    profile.LastName = userData.LastName;
                    profile.Email = userData.Email;
                    profile.ProfilePictureUrl = userData.ProfilePictureUrl;
                }
            }

            return View(profile);
        }


        // POST: /Participant/UploadProfilePicture
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadProfilePicture(IFormFile? profilePicture)
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            if (profilePicture != null && profilePicture.Length > 0 && userId != null)
            {
                var client = _httpClientFactory.CreateClient("RaceDayAPI");
                using var contentStream = new MultipartFormDataContent();
                using var fileStream = profilePicture.OpenReadStream();
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(profilePicture.ContentType);
                contentStream.Add(fileContent, "file", profilePicture.FileName);

                var response = await client.PostAsync($"api/auth/{userId}/upload-profile-picture", contentStream);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Profile picture updated successfully!";
                } 
                else
                {
                    TempData["ErrorMessage"] = "Failed to upload profile picture.";
                }
            }

            return RedirectToAction("Profile");
        }
    }
}
