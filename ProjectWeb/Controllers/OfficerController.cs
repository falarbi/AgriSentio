using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectWeb.Models.Data.Services;
using ProjectWeb.Models.Data.ViewModels;
using ProjectWeb.Models.Data.ProjectWorkContext;
using System.Linq;

namespace ProjectWeb.Controllers
{
    public class OfficerController : Controller
    {
        private readonly OfficerService _officerService;
        private readonly UserService _userService;
        private readonly FarmerService _farmerService;
        private readonly ILogger<OfficerController> _logger;

        public OfficerController(OfficerService officerService, UserService userService, FarmerService farmerService, ILogger<OfficerController> logger)
        {
            _officerService = officerService;
            _userService = userService;
            _farmerService = farmerService;
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Officer")
                return RedirectToAction("AccessDenied", "User");

            var officer = _officerService.GetByUserId(userId);
            if (officer == null)
            {
                // redirect to completion page
                return RedirectToAction("CompleteProfile");
            }

            return View(officer);
        }

        // GET: /Officer/Farmers
        public IActionResult Farmers()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Officer")
                return RedirectToAction("AccessDenied", "User");

            var officer = _officerService.GetByUserId(userId);
            if (officer == null)
            {
                // no officer profile yet — ask to complete it first
                return RedirectToAction("CompleteProfile");
            }

            
            var farmers = _farmerService.GetFarmersByRegion(officer.Region);

            var model = farmers.Select(f => new FarmerViewModel
            {
                Farmerid = f.Farmerid,
                Firstname = f.Firstname,
                Lastname = f.Lastname,
                Location = f.Location,
                Region = f.Region,
                Userid = f.Userid,
                UserEmail = f.User?.Email ?? string.Empty,
                UserName = f.User != null ? $"{f.User.Firstname} {f.User.Lastname}" : string.Empty
            }).ToList();

            ViewBag.Farmer = farmers;

            return View(model);
        }

        // GET: /Officer/CompleteProfile
        [HttpGet]
        public IActionResult CompleteProfile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            // If profile already exists, go to dashboard
            var existing = _officerService.GetByUserId(userId);
            if (existing != null)
                return RedirectToAction("Dashboard");

            var userVm = _userService.GetUser(userId);
            if (userVm == null || userVm.Userid == 0)
                return RedirectToAction("Create", "User");

            var model = new OfficerViewModel
            {
                Userid = userId,
                UserName = $"{userVm.Firstname} {userVm.Lastname}",
                UserEmail = userVm.Email,
                // Region/Department left empty for the officer to fill
            };

            return View(model);
        }

        // POST: /Officer/CompleteProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompleteProfile(OfficerViewModel model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var sessionUserId))
                return RedirectToAction("Login", "User");

            // enforce that the logged-in user can only create their own officer profile
            if (model.Userid != sessionUserId)
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            var existing = _officerService.GetByUserId(model.Userid);
            if (existing != null)
                return RedirectToAction("Dashboard");

            var userVm = _userService.GetUser(model.Userid);
            if (userVm == null || userVm.Userid == 0)
            {
                ModelState.AddModelError(string.Empty, "User account not found.");
                return View(model);
            }

            var officerEntity = new Officer
            {
                // copy name for convenience (authoritative name remains in User table)
                Region = model.Region,
                Department = model.Department,
                Userid = model.Userid
            };

            var ok = _officerService.AddOfficer(officerEntity);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Unable to save officer profile.");
                return View(model);
            }

            // redirect back to dashboard (now profile exists)
            return RedirectToAction("Dashboard");
        }
        // GET: /Officer/Settings
        [HttpGet]
        public IActionResult Settings()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Officer")
                return RedirectToAction("AccessDenied", "User");

            var officer = _officerService.GetByUserId(userId);
            if (officer == null)
                return RedirectToAction("CompleteProfile");

            ViewBag.OfficerName = $"{officer.User?.Firstname} {officer.User?.Lastname}";
            return View();
        }
        // GET: /Officer/EditProfile?userId=123
        [HttpGet]
        public IActionResult EditProfile(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return BadRequest();

            var officer = _officerService.GetByUserId(Convert.ToInt32(userId));
            if (officer == null) return NotFound();

            // Map entity to view model (assumes OfficerViewModel exists)
            var vm = new ProjectWeb.Models.Data.ViewModels.OfficerViewModel
            {
                Userid = officer.Userid,
                UserName = officer.User?.Firstname + " " + officer.User?.Lastname,
                UserEmail = officer.User?.Email,
                Region = officer.Region,
                Department = officer.Department
            };

            return View(vm);
        }

        // POST: /Officer/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(ProjectWeb.Models.Data.ViewModels.OfficerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Update officer record
                var updated = _officerService.GetByUserId(model.Userid);
                if (updated == null) return NotFound();

                updated.Region = model.Region;
                updated.Department = model.Department;

                _officerService.UpdateOfficer(updated); // implement this in your service if missing

                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Dashboard", "Officer");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating officer profile for user {UserId}", model.Userid);
                ModelState.AddModelError(string.Empty, "Unable to save changes.");
                return View(model);
            }
        }
        public IActionResult Insights()
        {
            // The view is a static message (Views/Farmer/Insights.cshtml)
            return View();
        }
    }

}

