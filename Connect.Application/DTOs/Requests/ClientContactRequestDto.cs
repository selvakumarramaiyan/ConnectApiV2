
using System.ComponentModel.DataAnnotations;


namespace Connect.Application.DTOs.Requests
{
    public class ClientContactRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Contact ID.")]
        public int Ccid { get; set; }              // 0 = create, > 0 = update

        [Required(ErrorMessage = "Contact Name is required.")]
        [StringLength(500, ErrorMessage = "Contact Name cannot exceed 500 characters.")]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Designation is required.")]
        [StringLength(400, ErrorMessage = "Designation cannot exceed 400 characters.")]
        public string? Designation { get; set; }

        [StringLength(10, ErrorMessage = "Country/Area Code cannot exceed 10 characters.")]
        public string? Code { get; set; }

        [Required(ErrorMessage = "Contact Number is required.")]
        [RegularExpression(@"^(?:\d{3}-\d{3}-\d{4}\s+(?:ext|X)\s+\d+|\d{10})$", ErrorMessage = "Contact Number must be 10 digits or in the format 123-456-7890 ext 123.")]
        [StringLength(20, ErrorMessage = "Contact Number cannot exceed 20 characters.")]
        public string? ContactNumber { get; set; }

        [StringLength(10, ErrorMessage = "Extension cannot exceed 10 characters.")]
        public string? Extension { get; set; }

        [Required(ErrorMessage = "Email ID is required.")]
        [StringLength(150, ErrorMessage = "Email ID cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "Email ID is not valid.")]
        public string? EmailId { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }
    }
}
