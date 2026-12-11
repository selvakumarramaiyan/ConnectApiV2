using System.ComponentModel.DataAnnotations;


namespace Connect.Application.DTOs.Requests
{
    public class UserClientsAssignRequestDto
    {
        public int Id { get; set; }   // 0 = create, > 0 = update (set by the controller)

        [Required, Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public string ClientId { get; set; } = string.Empty;   // CSV, e.g. "1,5,9"
    }

}
