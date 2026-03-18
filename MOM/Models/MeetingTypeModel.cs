using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingTypeModel
    {
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Meeting Type Name is required.")]
        [StringLength(100, ErrorMessage = "Meeting Type Name cannot exceed 100 characters.")]
        [Display(Name = "Meeting Type Name")]
        public string MeetingTypeName { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }
    }
}
