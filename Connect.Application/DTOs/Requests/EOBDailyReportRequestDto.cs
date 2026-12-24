using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class EOBDailyReportRequestDto
    {
        [Required(ErrorMessage = "Please select at least one client.")]
        [MinLength(1, ErrorMessage = "At least one Client ID is required.")]
        public List<int>? ClientIDs { get; set; }

        [Required(ErrorMessage = "Processor ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Processor ID.")]
        public int ProcessorID { get; set; }

        [Required(ErrorMessage = "Process Date is required.")]
        public DateTime ProcessDate { get; set; }
    }
}
