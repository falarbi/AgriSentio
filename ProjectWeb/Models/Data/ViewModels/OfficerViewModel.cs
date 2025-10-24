using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectWeb.Models.Data.ViewModels
{
    public class OfficerViewModel
    {
        [Key]
        public int Officerid { get; set; }

        [DisplayName("Region")]
        [Required(ErrorMessage = "Region is required")]
        public string Region { get; set; } = string.Empty;

        [DisplayName("Department")]
        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [ForeignKey("User")]
        [DisplayName("Linked User")]
        [Required(ErrorMessage = "A linked user is required")]
        public int Userid { get; set; }

        // Read-only display fields populated by controller/service
        [DisplayName("User Email")]
        public string UserEmail { get; set; } = string.Empty;

        [DisplayName("User Name")]
        public string UserName { get; set; } = string.Empty;

        // Select list for assigning an existing User when creating/editing an Officer
        public IEnumerable<SelectListItem> Users { get; set; } = new List<SelectListItem>();
    }
}
