using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ProjectWorkContext;

namespace ProjectWeb.Models.Data.Services
{
    public class OfficerService
    {
        private readonly ProjectWorkContext.ProjectWorkContext _context;

        public OfficerService(ProjectWorkContext.ProjectWorkContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // Return all officers (including linked User)
        public List<Officer> GetOfficers()
        {
            return _context.Officers
                .Include(o => o.User)
                .ToList();
        }

        // Get officer by primary key
        public Officer? GetOfficer(int officerId)
        {
            return _context.Officers
                .Include(o => o.User)
                .FirstOrDefault(o => o.Officerid == officerId);
        }

        // Get officer by linked user id
        public Officer? GetByUserId(int userId)
        {
            return _context.Officers
                .Include(o => o.User)
                .FirstOrDefault(o => o.Userid == userId);
        }

        // Get officers filtered by region
        public List<Officer> GetOfficersByRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region)) return new List<Officer>();
            return _context.Officers
                .Include(o => o.User)
                .Where(o => o.Region == region)
                .ToList();
        }

        // Add officer
        public bool AddOfficer(Officer officer)
        {
            if (officer == null) throw new ArgumentNullException(nameof(officer));
            _context.Officers.Add(officer);
            _context.SaveChanges();
            return true;
        }

        // Update existing officer
        public bool UpdateOfficer(Officer updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));

            var officer = _context.Officers.FirstOrDefault(o => o.Officerid == updated.Officerid);
            if (officer == null) return false;

            officer.Region = updated.Region;
            officer.Department = updated.Department;
            officer.Userid = updated.Userid;

            _context.Officers.Update(officer);
            _context.SaveChanges();
            return true;
        }

        // Delete officer
        public bool DeleteOfficer(int officerId)
        {
            var officer = _context.Officers.FirstOrDefault(o => o.Officerid == officerId);
            if (officer == null) return false;

            _context.Officers.Remove(officer);
            _context.SaveChanges();
            return true;
        }
    }
}
