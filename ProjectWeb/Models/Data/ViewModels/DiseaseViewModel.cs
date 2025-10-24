using System.ComponentModel.DataAnnotations;

namespace ProjectWeb.Models.Data.ViewModels
{

    public class DiseaseViewModel
    {
        [Key]
        public int Diseaseid { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Disease Name")]
        public string? Diseasename { get; set; }

        [Required]
        [StringLength(1000)]
        public string? Symptoms { get; set; }

        [StringLength(4000)]
        public string? Description { get; set; }

        [StringLength(2000)]
        public string? Prevention { get; set; }
    }
}