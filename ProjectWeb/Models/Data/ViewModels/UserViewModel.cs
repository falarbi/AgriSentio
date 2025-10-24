using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectWeb.Models.Data.ViewModels
{
    public class UserViewModel
    {
        [Key]   
        public int Userid { get; set; }

        [DisplayName("First Name")]
        [Required(ErrorMessage = "First name is required")]
        public string Firstname { get; set; } = null!;

        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Last name is required")]
        public string Lastname { get; set; } = null!;

        [DisplayName("Phone Number")]
        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(10, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        public string Phonenumber { get; set; } = null!;

        [DisplayName("Email")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = null!;

        [DisplayName("Password")]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;

        [ForeignKey("Role")]
        [DisplayName("Role")]
        public int Roleid { get; set; }

        // Display-friendly role name populated by the service
        public string RoleName { get; set; } = string.Empty;

        // Select list for Create/Edit views; populated by controller/service
        public IEnumerable<SelectListItem> Roles { get; set; } = new List<SelectListItem>();
    }
}
