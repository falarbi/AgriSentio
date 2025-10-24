using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ProjectWorkContext;

namespace ProjectWeb.Models.Data.Services
{
    public class CropService
    {
        private readonly ProjectWorkContext.ProjectWorkContext _context;

        public CropService(ProjectWorkContext.ProjectWorkContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // All crops (includes Farmer)
        public List<Crop> GetCrops()
        {
            return _context.Crops
                .Include(c => c.Farmer)
                .ThenInclude(f => f.User)
                .ToList();
        }

        // Crops for a specific farmer id
        public List<Crop> GetCropsByFarmerId(int farmerId)
        {
            return _context.Crops
                .Include(c => c.Farmer)
                .Where(c => c.Farmerid == farmerId)
                .ToList();
        }

        // Crops filtered by farmer region
        public List<Crop> GetCropsByRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region)) return new List<Crop>();

            return _context.Crops
                .Include(c => c.Farmer)
                .ThenInclude(f => f.User)
                .Where(c => c.Farmer.Region == region)
                .ToList();
        }

        // Single crop
        public Crop? GetCrop(int cropId)
        {
            return _context.Crops
                .Include(c => c.Farmer)
                .ThenInclude(f => f.User)
                .FirstOrDefault(c => c.Cropid == cropId);
        }

        // Create
        public bool AddCrop(Crop crop)
        {
            if (crop == null) throw new ArgumentNullException(nameof(crop));
            _context.Crops.Add(crop);
            _context.SaveChanges();
            return true;
        }

        // Update
        public bool UpdateCrop(Crop updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));
            var crop = _context.Crops.FirstOrDefault(c => c.Cropid == updated.Cropid);
            if (crop == null) return false;

            crop.Cropname = updated.Cropname;
            crop.Farmerid = updated.Farmerid;

            _context.Crops.Update(crop);
            _context.SaveChanges();
            return true;
        }

        // Delete
        public bool DeleteCrop(int cropId)
        {
            var crop = _context.Crops.FirstOrDefault(c => c.Cropid == cropId);
            if (crop == null) return false;
            _context.Crops.Remove(crop);
            _context.SaveChanges();
            return true;
        }
    }
}
