using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using ProjectWeb.Models.Data.Services;
using ProjectWeb.Models.Data.ViewModels;
using System;
using System.Linq;

namespace ProjectWeb.Controllers
{
    public class UserController : Controller
    {
        private readonly UserService _userService;
        private readonly OfficerService _officerService;
        private readonly FarmerService _farmerService;
        private readonly ILogger<UserController> _logger;

        public UserController(UserService userService, OfficerService officerService, FarmerService farmerService, ILogger<UserController> logger)
        {
            _userService = userService;
            _officerService = officerService;
            _farmerService = farmerService;
            _logger = logger;
        }

        // GET: /User/Login
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /User/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // return with validation messages visible
                return View(model);
            }

            var user = _userService.Authenticate(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            // Store session values
            HttpContext.Session.SetString("UserId", user.Userid.ToString());
            HttpContext.Session.SetString("UserName", $"{user.Firstname} {user.Lastname}");
            HttpContext.Session.SetString("Role", user.RoleName);

            // Redirect based on role and profile existence
            if (user.RoleName.Equals("Officer", StringComparison.OrdinalIgnoreCase))
            {
                var officerProfile = _officerService.GetByUserId(user.Userid);
                if (officerProfile == null)
                    return RedirectToAction("CompleteProfile", "Officer"); // first complete profile
                return RedirectToAction("Dashboard", "Officer");
            }
            else if (user.RoleName.Equals("Farmer", StringComparison.OrdinalIgnoreCase))
            {
                var farmerProfile = _farmerService.GetByUserId(user.Userid);
                if (farmerProfile == null)
                    return RedirectToAction("CompleteProfile", "Farmer"); // first complete profile
                return RedirectToAction("Dashboard", "Farmer");
            }

            // fallback for unknown roles
            return RedirectToAction("Index", "Home");
        }

        // GET: /User/Create (Register)
        [AllowAnonymous]
        public IActionResult Create()
        {
            var model = new UserViewModel
            {
                Roles = _userService.GetRoleSelectList()
            };
            return View(model);
        }

        // POST: /User/Create
        // (file: Controllers/UserController.cs)
        // Replace the successful non-AJAX redirect target from Login to Home/Index.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public IActionResult Create(UserViewModel model)
        {
            // Ensure roles are available if validation fails and we re-render the view
            if (model.Roles == null)
                model.Roles = _userService.GetRoleSelectList();

            // If the page form is invalid, return JSON for AJAX or re-render for normal POST
            if (!ModelState.IsValid)
            {
                if (IsAjaxRequest())
                    return Json(new { success = false, errors = GetModelErrors() });

                // return with validation messages visible
                return View(model);
            }

            try
            {
                bool result = _userService.AddUser(model);
                if (result)
                {
                    // If AJAX, return JSON success so client can close modal and show message.
                    if (IsAjaxRequest())
                    {
                        return Json(new { success = true, message = "Registration successful. Please log in." });
                    }

                    // After registration, set TempData and redirect to Home/Index so the landing page shows the success message
                    TempData["Success"] = "Registration successful. You can now log in.";
                    return RedirectToAction("Index", "Home"); // <-- changed target
                }

                // Add a model-level error if AddUser returned false
                ModelState.AddModelError(string.Empty, "Unable to add user. Please try again or contact support.");
            }
            catch (Exception ex)
            {
                // Log full exception and show a friendly message
                _logger.LogError(ex, "Error saving user during registration for email {Email}", model?.Email);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while saving your account. Please try again.");
            }

            // If we got here, something failed; ensure roles repopulated and return appropriate response.
            model.Roles = model.Roles ?? _userService.GetRoleSelectList();

            if (IsAjaxRequest())
                return Json(new { success = false, errors = GetModelErrors() });

            return View(model);
        }

        // new endpoint: return roles as simple JSON for populating the modal select
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetRoles()
        {
            try
            {
                var selectList = _userService.GetRoleSelectList();
                // map to simple objects
                var roles = selectList.Select(r => new { value = r.Value, text = r.Text }).ToList();
                return Json(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching role list for modal");
                return StatusCode(500, "Unable to load roles.");
            }
        }

        // Logout (POST): clear session and redirect to Home/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // helper: detect AJAX (XMLHttpRequest) submissions
        private bool IsAjaxRequest()
        {
            return Request?.Headers != null
                && Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        // helper: extract model state errors as string[]
        private string[] GetModelErrors()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? e.Exception?.Message : e.ErrorMessage)
                .Where(msg => !string.IsNullOrWhiteSpace(msg))
                .ToArray();
        }

        // ... other actions unchanged ...
    }
}