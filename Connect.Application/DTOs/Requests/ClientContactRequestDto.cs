using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientContactRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Contact ID.")]
        public int Ccid { get; set; }              // 0 = create, > 0 = update

        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Contact Name is required.")]
        [StringLength(500, ErrorMessage = "Contact Name cannot exceed 500 characters.")]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Designation is required.")]
        [StringLength(400, ErrorMessage = "Designation cannot exceed 400 characters.")]
        public string? Designation { get; set; }

        [Required(ErrorMessage = "Contact Number is required.")]
        [RegularExpression(@"^(?:\d{3}-\d{3}-\d{4}\s+(?:ext|X)\s+\d+|\d{10})$",ErrorMessage = "Contact Number must be 10 digits or in the format 123-456-7890 ext 123.")]
        [StringLength(20, ErrorMessage = "Contact Number cannot exceed 20 characters.")]
        public string? ContactNumber { get; set; }

        [Required(ErrorMessage = "Email ID is required.")]
        [StringLength(150, ErrorMessage = "Email ID cannot exceed 150 characters.")]
        [EmailAddress(ErrorMessage = "Email ID is not valid.")]
        public string? EmailId { get; set; }

    }
}
