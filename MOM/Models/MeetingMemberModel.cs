using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingMemberModel
    {
        public int MeetingMemberID { get; set; }

        [Required(ErrorMessage = "Meeting ID is required.")]
        [Display(Name = "Meeting ID")]
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Staff ID is required.")]
        [Display(Name = "Staff ID")]
        public int StaffID { get; set; }

        [Display(Name = "Is Present")]
        public bool IsPresent { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        // Display Properties
        public string? StaffName { get; set; }
        public DateTime? MeetingDate { get; set; }
    }
}
