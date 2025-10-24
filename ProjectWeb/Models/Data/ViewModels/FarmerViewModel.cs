using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectWeb.Models.Data.ViewModels
{
    public class FarmerViewModel
    {
        [Key]
        public int Farmerid { get; set; }

        [DisplayName("First Name")]
        [Required(ErrorMessage = "First name is required")]
        public string Firstname { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Last name is required")]
        public string Lastname { get; set; } = string.Empty;

        [DisplayName("Location")]
        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [DisplayName("Region")]
        [Required(ErrorMessage = "Region is required")]
        public string Region { get; set; } = string.Empty;

        [ForeignKey("User")]
        [DisplayName("Linked User")]
        [Required(ErrorMessage = "A linked user is required")]
        public int Userid { get; set; }

        // Read-only display fields populated by the service/controller
        [DisplayName("User Email")]
        public string UserEmail { get; set; } = string.Empty;

        [DisplayName("User Name")]
        public string UserName { get; set; } = string.Empty;

        // Select list for assigning an existing User when creating/editing a Farmer
        public IEnumerable<SelectListItem> Users { get; set; } = new List<SelectListItem>();
    }
}
