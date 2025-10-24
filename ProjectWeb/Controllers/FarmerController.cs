using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectWeb.Models.Data.Services;
using ProjectWeb.Models.Data.ViewModels;
using ProjectWeb.Models.Data.ProjectWorkContext;
using System;
using System.Linq;

namespace ProjectWeb.Controllers
{
    public class FarmerController : Controller
    {
        private readonly FarmerService _farmerService;
        private readonly UserService _userService;
        private readonly CropService _cropService;
        ILogger<FarmerController> _logger;

        public FarmerController(FarmerService farmerService, UserService userService, CropService cropService, ILogger<FarmerController> logger)
        {
            _farmerService = farmerService;
            _userService = userService;
            _cropService = cropService;
            _logger = logger;
        }

        // Farmer Details
        public IActionResult Details(int id)
        {
            var farmer = _farmerService.GetFarmer(id);
            if (farmer == null)
                return NotFound();

            var vm = new FarmerViewModel
            {
                Farmerid = farmer.Farmerid,
                Firstname = farmer.Firstname,
                Lastname = farmer.Lastname,
                Region = farmer.Region,
                Location = farmer.Location,
                Userid = farmer.Userid,
                UserEmail = farmer.User?.Email ?? string.Empty
            };

            return View(vm);
        }


        // Dashboard: if Farmer profile missing, send user to CompleteProfile
        public IActionResult Dashboard()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            // enforce role (session-based)
            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmerService.GetByUserId(userId);
            if (farmer == null)
            {
                // redirect to completion page (no extra query string needed)
                return RedirectToAction("CompleteProfile");
            }

            // Populate recent crop records for dashboard summary (last 8)
            try
            {
                // Crop entity does not have CreatedAt — order by Cropid (descending) as a safe fallback.
                var crops = _cropService.GetCropsByFarmerId(farmer.Farmerid)
                    .OrderByDescending(c => c.Cropid)
                    .Take(8)
                    .Select(c => new CropViewModel
                    {
                        Cropid = c.Cropid,
                        Cropname = c.Cropname,
                        Farmerid = c.Farmerid,
                        FarmerName = $"{farmer.Firstname} {farmer.Lastname}",
                        FarmerEmail = farmer.User?.Email ?? string.Empty
                        // do not include CreatedAt here — crop entity doesn't have it
                    }).ToList();

                ViewBag.RecentRecords = crops;
            }
            catch
            {
                ViewBag.RecentRecords = Enumerable.Empty<CropViewModel>();
            }

            ViewBag.UserId = userId; // used for links to User/Edit

            // Farmer exists — return normal dashboard view (pass farmer as model)
            return View(farmer);
        }

        // GET: /Farmer/CompleteProfile
        [HttpGet]
        public IActionResult CompleteProfile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            // only the logged-in user may complete their profile
            var existing = _farmerService.GetByUserId(userId);
            if (existing != null)
                return RedirectToAction("Dashboard");

            var userVm = _userService.GetUser(userId);
            if (userVm == null || userVm.Userid == 0)
                return RedirectToAction("Create", "User");

            var model = new FarmerViewModel
            {
                Userid = userId,
                Firstname = userVm.Firstname,
                Lastname = userVm.Lastname,
                UserEmail = userVm.Email,
                UserName = $"{userVm.Firstname} {userVm.Lastname}"
            };

            return View(model);
        }

        // POST: /Farmer/CompleteProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompleteProfile(FarmerViewModel model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var sessionUserId))
                return RedirectToAction("Login", "User");

            // enforce that the logged-in user can only create their own farmer profile
            if (model.Userid != sessionUserId)
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            var existing = _farmerService.GetByUserId(model.Userid);
            if (existing != null)
                return RedirectToAction("Dashboard");

            var userVm = _userService.GetUser(model.Userid);
            if (userVm == null || userVm.Userid == 0)
            {
                ModelState.AddModelError(string.Empty, "User account not found.");
                return View(model);
            }

            var farmerEntity = new Farmer
            {
                Firstname = userVm.Firstname,
                Lastname = userVm.Lastname,
                Location = model.Location,
                Region = model.Region,
                Userid = model.Userid
            };

            var ok = _farmerService.AddFarmer(farmerEntity);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Unable to save farmer profile.");
                return View(model);
            }

            return RedirectToAction("Dashboard");
        }
        [HttpGet]
        public IActionResult Edit(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return BadRequest();

            var farmer = _farmerService.GetByUserId(Convert.ToInt32(userId));
            if (farmer == null) return NotFound();

            var vm = new ProjectWeb.Models.Data.ViewModels.FarmerViewModel
            {
                Farmerid = farmer.Farmerid,
                Firstname = farmer.User?.Firstname,
                Lastname = farmer.User?.Lastname,
                Region = farmer.Region,
                Location = farmer.Location,
                UserEmail = farmer.User?.Email
            };

            return View(vm);
        }

        // POST: /Farmer/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProjectWeb.Models.Data.ViewModels.FarmerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var existing = _farmerService.GetFarmer(model.Farmerid);
                if (existing == null) return NotFound();

                existing.Region = model.Region;
                existing.Location = model.Location;

                _farmerService.UpdateFarmer(existing); // implement or adapt to your service

                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Dashboard", "Farmer");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating farmer profile id {Id}", model.Farmerid);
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