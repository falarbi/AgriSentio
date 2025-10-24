using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ProjectWorkContext;

namespace ProjectWeb.Models.Data.Services
{
    public class DiseaseService
    {
        private readonly ProjectWorkContext.ProjectWorkContext _context;

        public DiseaseService(ProjectWorkContext.ProjectWorkContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // All diseases (includes Diagnoses collection)
        public List<Disease> GetDiseases()
        {
            return _context.Diseases
                .Include(d => d.Diagnoses)
                .OrderBy(d => d.Diseasename)
                .ToList();
        }

        // Search diseases by name (case-insensitive contains)
        public List<Disease> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return GetDiseases();

            return _context.Diseases
                .Include(d => d.Diagnoses)
                .Where(d => EF.Functions.Like(d.Diseasename, $"%{name.Trim()}%"))
                .OrderBy(d => d.Diseasename)
                .ToList();
        }

        // Single disease by id
        public Disease? GetDisease(int diseaseId)
        {
            return _context.Diseases
                .Include(d => d.Diagnoses)
                .FirstOrDefault(d => d.Diseaseid == diseaseId);
        }

        // Create
        public bool AddDisease(Disease disease)
        {
            if (disease == null) throw new ArgumentNullException(nameof(disease));
            _context.Diseases.Add(disease);
            _context.SaveChanges();
            return true;
        }

        // Update
        public bool UpdateDisease(Disease updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));
            var entity = _context.Diseases.FirstOrDefault(d => d.Diseaseid == updated.Diseaseid);
            if (entity == null) return false;

            entity.Diseasename = updated.Diseasename;
            entity.Symptoms = updated.Symptoms;
            entity.Description = updated.Description;
            entity.Prevention = updated.Prevention;

            _context.Diseases.Update(entity);
            _context.SaveChanges();
            return true;
        }

        // Delete
        public bool DeleteDisease(int diseaseId)
        {
            var entity = _context.Diseases.FirstOrDefault(d => d.Diseaseid == diseaseId);
            if (entity == null) return false;
            _context.Diseases.Remove(entity);
            _context.SaveChanges();
            return true;
        }
    }
}
