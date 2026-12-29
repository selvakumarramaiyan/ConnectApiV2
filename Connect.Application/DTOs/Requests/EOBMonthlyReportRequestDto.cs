using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class EOBMonthlyReportRequestDto
    {
        [Required(ErrorMessage = "Please select at least one client.")]
        [MinLength(1, ErrorMessage = "At least one Client ID is required.")]
        public List<int>? ClientIDs { get; set; }

        [Required(ErrorMessage = "Processor ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Processor ID.")]
        public int ProcessorID { get; set; }

        [Required(ErrorMessage = "Month is required.")]
        [Range(1, 12, ErrorMessage = "Please select a valid month.")]
        public int Month { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [Range(2000, 2100, ErrorMessage = "Please select a valid year.")]
        public int Year { get; set; }
    }
}
