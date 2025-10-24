using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProjectWeb.Models.Data.ViewModels
{
    public class CropViewModel
    {
        [Key]
        public int Cropid { get; set; }

        [DisplayName("Crop Name")]
        [Required(ErrorMessage = "Crop name is required")]
        public string Cropname { get; set; } = string.Empty;

        [DisplayName("Farmer")]
        [Required(ErrorMessage = "Farmer is required")]
        public int Farmerid { get; set; }

        // Display fields
        [DisplayName("Farmer Name")]
        public string FarmerName { get; set; } = string.Empty;

        [DisplayName("Farmer Email")]
        public string FarmerEmail { get; set; } = string.Empty;
    }
}
