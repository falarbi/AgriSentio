using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectWeb.Models.Data.ProjectWorkContext;
using ProjectWeb.Models.Data.Services;
using ProjectWeb.Models.Data.ViewModels;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ProjectWeb.Controllers
{
    public class DiseaseController : Controller
    {
        private readonly DiseaseService _diseaseService;
        private readonly ILogger<DiseaseController> _logger;

        public DiseaseController(DiseaseService diseaseService, ILogger<DiseaseController> logger)
        {
            _diseaseService = diseaseService ?? throw new ArgumentNullException(nameof(diseaseService));
            _logger = logger;
        }

        // helper: map entity -> viewmodel
        private static DiseaseViewModel ToViewModel(Disease d)
        {
            if (d == null) return null!;
            return new DiseaseViewModel
            {
                Diseaseid = d.Diseaseid,
                Diseasename = d.Diseasename,
                Symptoms = d.Symptoms,
                Description = d.Description,
                Prevention = d.Prevention
            };
        }

        // helper: map viewmodel -> entity (used for Create/Edit)
        private static Disease ToEntity(DiseaseViewModel vm)
        {
            if (vm == null) throw new ArgumentNullException(nameof(vm));
            return new Disease
            {
                Diseaseid = vm.Diseaseid,
                Diseasename = vm.Diseasename ?? string.Empty,
                Symptoms = vm.Symptoms ?? string.Empty,
                Description = vm.Description ?? string.Empty,
                Prevention = vm.Prevention ?? string.Empty
            };
        }

        // GET: /Disease
        public IActionResult Index()
        {
            var entities = _diseaseService.GetDiseases();
            var vms = entities.Select(ToViewModel).ToList();
            return View(vms); // view expects IEnumerable<DiseaseViewModel>
        }

        // GET: /Disease/Details/5
        public IActionResult Details(int id)
        {
            var entity = _diseaseService.GetDisease(id);
            if (entity == null) return NotFound();
            var vm = ToViewModel(entity);
            return View(vm);
        }

        // GET: /Disease/Create
        public IActionResult Create()
        {
            var vm = new DiseaseViewModel();
            return View(vm);
        }

        // POST: /Disease/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DiseaseViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var entity = ToEntity(model);
                var ok = _diseaseService.AddDisease(entity);
                if (ok)
                {
                    TempData["Success"] = "Disease added successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Unable to save disease. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating disease");
                ModelState.AddModelError(string.Empty, "Unexpected error while saving disease.");
            }

            return View(model);
        }

        // GET: /Disease/Edit/5
        public IActionResult Edit(int id)
        {
            var entity = _diseaseService.GetDisease(id);
            if (entity == null) return NotFound();
            var vm = ToViewModel(entity);
            return View(vm);
        }

        // POST: /Disease/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DiseaseViewModel model)
        {
            if (id != model.Diseaseid) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            try
            {
                var updatedEntity = ToEntity(model);
                var ok = _diseaseService.UpdateDisease(updatedEntity);
                if (ok)
                {
                    TempData["Success"] = "Disease updated.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Unable to update disease. It may have been removed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating disease id {Id}", id);
                ModelState.AddModelError(string.Empty, "Unexpected error while updating disease.");
            }

            return View(model);
        }

        // GET: /Disease/Delete/5
        public IActionResult Delete(int id)
        {
            var entity = _diseaseService.GetDisease(id);
            if (entity == null) return NotFound();
            var vm = ToViewModel(entity);
            return View(vm);
        }

        // POST: /Disease/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var ok = _diseaseService.DeleteDisease(id);
                if (ok)
                {
                    TempData["Success"] = "Disease removed.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Unable to delete disease (not found).";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting disease id {Id}", id);
                TempData["Error"] = "Unexpected error while deleting disease.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}