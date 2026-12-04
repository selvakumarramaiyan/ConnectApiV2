using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class AgencySaveRequestDto
    {
        public int AgencyID { get; set; }
        [Required(ErrorMessage = "Agency Name is required.")]
        [StringLength(500, ErrorMessage = "Agency Name cannot exceed 500 characters.")]
        public string AgencyName { get; set; } = string.Empty;
    }
}
