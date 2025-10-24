using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ProjectWorkContext;

namespace ProjectWeb.Models.Data.Services
{
    public class FarmerService
    {
        private readonly ProjectWorkContext.ProjectWorkContext _context;
 
        public FarmerService(ProjectWorkContext.ProjectWorkContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // Return all farmers (including linked User for display)
        public List<Farmer> GetFarmers()
        {
            return _context.Farmers
                .Include(f => f.User)
                .ToList();
        }

        // Get farmers filtered by region
        public List<Farmer> GetFarmersByRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region)) return new List<Farmer>();

            return _context.Farmers
                .Include(f => f.User)
                .Where(f => f.Region == region)
                .ToList();
        }

        // Get farmer by primary key
        public Farmer? GetFarmer(int farmerId)
        {
            return _context.Farmers
                .Include(f => f.User)
                .FirstOrDefault(f => f.Farmerid == farmerId);
        }

        // Get farmer by linked user id
        public Farmer? GetByUserId(int userId)
        {
            return _context.Farmers
                .Include(f => f.User)
                .FirstOrDefault(f => f.Userid == userId);
        }

        // Add a new farmer (accepts entity)
        public bool AddFarmer(Farmer farmer)
        {
            if (farmer == null) throw new ArgumentNullException(nameof(farmer));
            _context.Farmers.Add(farmer);
            _context.SaveChanges();
            return true;
        }

        // Update existing farmer
        public bool UpdateFarmer(Farmer updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));

            var farmer = _context.Farmers.FirstOrDefault(f => f.Farmerid == updated.Farmerid);
            if (farmer == null) return false;

            farmer.Firstname = updated.Firstname;
            farmer.Lastname = updated.Lastname;
            farmer.Location = updated.Location;
            farmer.Region = updated.Region;
            farmer.Userid = updated.Userid;

            _context.Farmers.Update(farmer);
            _context.SaveChanges();
            return true;
        }

        // Delete farmer
        public bool DeleteFarmer(int farmerId)
        {
            var farmer = _context.Farmers.FirstOrDefault(f => f.Farmerid == farmerId);
            if (farmer == null) return false;

            _context.Farmers.Remove(farmer);
            _context.SaveChanges();
            return true;
        }
    }
}
