using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectWeb.Models.Data.Services;
using ProjectWeb.Models.Data.ViewModels;
using ProjectWeb.Models.Data.ProjectWorkContext;
using System.Linq;

namespace ProjectWeb.Controllers
{
    public class CropController : Controller
    {
        private readonly CropService _cropService;
        private readonly FarmerService _farmer_service;

        public CropController(CropService cropService, FarmerService farmerService)
        {
            _cropService = cropService;
            _farmer_service = farmerService;
        }

        // List crops for the logged-in farmer
        public IActionResult ForFarmer()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null)
                return RedirectToAction("CompleteProfile", "Farmer");

            var crops = _cropService.GetCropsByFarmerId(farmer.Farmerid);
            var model = crops.Select(c => new CropViewModel
            {
                Cropid = c.Cropid,
                Cropname = c.Cropname,
                Farmerid = c.Farmerid,
                FarmerName = $"{farmer.Firstname} {farmer.Lastname}",
                FarmerEmail = farmer.User?.Email ?? string.Empty
            }).ToList();

            return View(model);
        }

        // GET: Create crop (farmer only)
        [HttpGet]
        public IActionResult Create()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null)
                return RedirectToAction("CompleteProfile", "Farmer");

            var vm = new CropViewModel
            {
                Farmerid = farmer.Farmerid,
                FarmerName = $"{farmer.Firstname} {farmer.Lastname}"
            };
            return View(vm);
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CropViewModel model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null)
                return RedirectToAction("CompleteProfile", "Farmer");

            // ensure farmer creates only for themselves
            if (model.Farmerid != farmer.Farmerid)
                return Forbid();

            if (!ModelState.IsValid)
            {
                model.FarmerName = $"{farmer.Firstname} {farmer.Lastname}";
                return View(model);
            }

            var crop = new Crop
            {
                Cropname = model.Cropname,
                Farmerid = model.Farmerid
            };
            _cropService.AddCrop(crop);

            return RedirectToAction(nameof(ForFarmer));
        }

        // GET: Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var crop = _cropService.GetCrop(id);
            if (crop == null) return NotFound();

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null) return RedirectToAction("CompleteProfile", "Farmer");

            // owner check
            if (crop.Farmerid != farmer.Farmerid) return Forbid();

            var vm = new CropViewModel
            {
                Cropid = crop.Cropid,
                Cropname = crop.Cropname,
                Farmerid = crop.Farmerid,
                FarmerName = $"{farmer.Firstname} {farmer.Lastname}"
            };

            return View(vm);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CropViewModel model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null) return RedirectToAction("CompleteProfile", "Farmer");

            // ensure owner
            if (model.Farmerid != farmer.Farmerid) return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            var crop = _cropService.GetCrop(model.Cropid);
            if (crop == null) return NotFound();
            if (crop.Farmerid != farmer.Farmerid) return Forbid();

            crop.Cropname = model.Cropname;
            _cropService.UpdateCrop(crop);

            return RedirectToAction(nameof(ForFarmer));
        }

        // GET: Details
        public IActionResult Details(int id)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            var crop = _cropService.GetCrop(id);
            if (crop == null) return NotFound();

            var farmer = _farmer_service.GetByUserId(userId);
            // only owner may view details in this simplified flow
            if (farmer == null || crop.Farmerid != farmer.Farmerid)
                return Forbid();

            var vm = new CropViewModel
            {
                Cropid = crop.Cropid,
                Cropname = crop.Cropname,
                Farmerid = crop.Farmerid,
                FarmerName = $"{crop.Farmer?.Firstname} {crop.Farmer?.Lastname}",
                FarmerEmail = crop.Farmer?.User?.Email ?? string.Empty
            };

            return View(vm);
        }

        // GET: Delete confirmation
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var crop = _cropService.GetCrop(id);
            if (crop == null) return NotFound();

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null) return RedirectToAction("CompleteProfile", "Farmer");

            if (crop.Farmerid != farmer.Farmerid) return Forbid();

            var vm = new CropViewModel
            {
                Cropid = crop.Cropid,
                Cropname = crop.Cropname,
                Farmerid = crop.Farmerid,
                FarmerName = $"{farmer.Firstname} {farmer.Lastname}"
            };

            return View(vm);
        }

        // POST: Delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "User");

            if (HttpContext.Session.GetString("Role") != "Farmer")
                return RedirectToAction("AccessDenied", "User");

            var farmer = _farmer_service.GetByUserId(userId);
            if (farmer == null) return RedirectToAction("CompleteProfile", "Farmer");

            var crop = _cropService.GetCrop(id);
            if (crop == null) return NotFound();
            if (crop.Farmerid != farmer.Farmerid) return Forbid();

            _cropService.DeleteCrop(id);
            return RedirectToAction(nameof(ForFarmer));
        }
    }
}
