using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class DepartmentModel
    {
        public int DepartmentID {  get; set; }

        [Required(ErrorMessage = "Department Name is required.")]
        [StringLength(100, ErrorMessage = "Department Name cannot exceed 100 characters.")]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        [StringLength(10, ErrorMessage = "Department Code cannot exceed 10 characters.")]
        [Display(Name = "Department Code")]
        public string? DepartmentCode { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        public DateTime? Created {  get; set; }

        public DateTime? Modified { get; set; }
    }
}