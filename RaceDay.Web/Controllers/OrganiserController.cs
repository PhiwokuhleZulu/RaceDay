using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using RaceDay.Web.Models;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RaceDay.Web.Controllers
{
    public class OrganiserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrganiserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private int? GetUserId() => HttpContext.Session.GetInt32("UserID");
        private string? GetUserRole() => HttpContext.Session.GetString("UserRole");

        private bool IsOrganiser()
        {
            var role = GetUserRole();
            return !string.IsNullOrEmpty(role) && role.Equals("Organiser", StringComparison.OrdinalIgnoreCase);

        }

        // GET: /Organiser/Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var client = _httpClientFactory.CreateClient("RaceDayAPI");

            var response = await client.GetAsync("api/events");
            var allEvents = new List<EventViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var events = JsonSerializer.Deserialize<List<EventViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (events != null)
                    if (events != null)
                    {
                        allEvents = events.Where(e => e.OrganiserID == userId).ToList();
                    }
            }

            var dashboardModel = new OrganiserDashboardViewModel
            {
                TotalEventsCreated = allEvents.Count,
                UpcomingEventsCount = allEvents.Count(e => e.EventDate >= DateTime.UtcNow),
                OrganiserEvents = allEvents
            };

            return View(dashboardModel);
        }


        // GET: /Organiser/Events
        [HttpGet]
        public async Task<IActionResult> Events()
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync("api/events");

            var organiserEvents = new List<EventViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var events = JsonSerializer.Deserialize<List<EventViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (events != null)
                {
                    organiserEvents = events.Where(e => e.OrganiserID == userId).ToList();
                }
            }

            return View(organiserEvents);
        }

        // GET: /Organiser/CreateEvent
        [HttpGet]
        public IActionResult CreateEvent()
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: /Organiser/CreateEvent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(CreateEventViewModel model, IFormFile? bannerImage)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);

            model.OrganiserID = GetUserId() ?? 0;
            var client = _httpClientFactory.CreateClient("RaceDayAPI");

            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/events", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var createdEvent = JsonSerializer.Deserialize<EventViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Uploading banner image if its provided
                if (bannerImage != null && bannerImage.Length > 0 && createdEvent != null)
                {
                    using var contentStream = new MultipartFormDataContent();
                    using var fileStream = bannerImage.OpenReadStream();
                    var fileContent = new StreamContent(fileStream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(bannerImage.ContentType);
                    contentStream.Add(fileContent, "file", bannerImage.FileName);

                    await client.PostAsync($"api/events/{createdEvent.EventID}/upload-banner", contentStream);
                }

                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction("Events");

            }

            ModelState.AddModelError(string.Empty, "Failed to create event. Please check your inputs.");
            return View(model);
        }

        // POST: /Organiser/DeleteEvent/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.DeleteAsync($"api/events/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Event deleted successfully!";
            } else
            {
                TempData["ErrorMessage"] = "Failed to delete event. Please try again.";
            }

            return RedirectToAction("Events");
        }

        // GET: /Organiser/Categories?eventId=1
        [HttpGet]
        public async Task<IActionResult> Categories(int eventId)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/events/{eventId}");

            if (!response.IsSuccessStatusCode) return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var ev = JsonSerializer.Deserialize<EventViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.Event = ev;
            return View(ev?.Categories ?? new List<CategoryViewModel>());
        }

        // POST: /Organiser/AddCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(int eventId, CreateCategoryViewModel model)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return RedirectToAction("Categories", new { eventId });

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"api/events/{eventId}/categories", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Category added successfully!";
            } else
            {
                TempData["ErrorMessage"] = "Failed to add category.";
            }

            return RedirectToAction("Categories", new { eventId });
        }

        // GET: /Organiser/Enrolments?eventId=1
        [HttpGet]
        public async Task <IActionResult> Enrolments(int eventId)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/enrollments/event/{eventId}");

            var roster = new List<EnrolmentViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                roster = JsonSerializer.Deserialize<List<EnrolmentViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                
            }

            ViewBag.EventID = eventId;
            return View(roster);
        }

        // GET: /Organiser/Results?eventId=1
        [HttpGet]
        public async Task<IActionResult> Results(int eventId)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var enrolmentsResponse = await client.GetAsync($"api/enrollments/event/{eventId}");

            var enrolments = new List<EnrolmentViewModel>();
            if (enrolmentsResponse.IsSuccessStatusCode)
            {
                var content = await enrolmentsResponse.Content.ReadAsStringAsync();
                enrolments = JsonSerializer.Deserialize<List<EnrolmentViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            ViewBag.EventID = eventId;
            return View(enrolments);
        }

        // POST: /Organiser/CaptureResult
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CaptureResult(CaptureResultViewModel model, int eventId)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            model.CapturedByOrganiserID = GetUserId() ?? 0;
            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var jsonContent = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/results", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Result recorded successfully!";
            } else
            {
                TempData["ErrorMessage"] = "Failed to record result. Result may already exist.";
            }
            return RedirectToAction("Results", new { eventId });
        }

        // GET: /Organiser/EditEvent/5
        [HttpGet]
        public async Task<IActionResult> EditEvent(int id)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("RaceDayAPI");
            var response = await client.GetAsync($"api/events/{id}");

            if (!response.IsSuccessStatusCode) return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var ev = JsonSerializer.Deserialize<EventViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (ev == null) return NotFound();

            var editModel = new EditEventViewModel
            {
                EventID = ev.EventID,
                EventName = ev.EventName,
                Description = ev.Description,
                EventDate = ev.EventDate,
                EventTime = ev.EventTime,
                Location = ev.Location,
                Distance = ev.Distance,
                EventType = ev.EventType,
                ExistingImageUrl = ev.ImageUrl
            };

            return View(editModel);
        }

        // POST: /Organiser/EditEvent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(EditEventViewModel model, IFormFile? bannerImage)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("RaceDayAPI");

            var payload = new
            {
                eventName = model.EventName,
                description = model.Description,
                eventDate = model.EventDate,
                eventTime = model.EventTime,
                location = model.Location,
                distance = model.Distance,
                eventType = model.EventType
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"api/events/{model.EventID}", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                // Upload new banner if a replacement file was provided
                if (bannerImage != null && bannerImage.Length > 0)
                {
                    using var contentStream = new MultipartFormDataContent();
                    using var fileStream = bannerImage.OpenReadStream();
                    var fileContent = new StreamContent(fileStream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(bannerImage.ContentType);
                    contentStream.Add(fileContent, "file", bannerImage.FileName);

                    await client.PostAsync($"api/events/{model.EventID}/upload-banner", contentStream);
                }

                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction("Events");
            }

            ModelState.AddModelError(string.Empty, "Failed to update event. Please check inputs.");
            return View(model);
        }
    }
}
