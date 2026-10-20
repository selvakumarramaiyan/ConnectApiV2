using System.ComponentModel.DataAnnotations;

namespace Connect.API.Models
{
    public class ProductionUploadForm
    {
        [Required]
        public IFormFile File { get; set; } = default!;

        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CreatedBy { get; set; } = string.Empty;
    }
}
