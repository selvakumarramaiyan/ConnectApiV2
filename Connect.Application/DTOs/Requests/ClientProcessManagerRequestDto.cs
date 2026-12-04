using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class ClientProcessManagerRequestDto
    {
        public int Id { get; set; }   // 0 = create, > 0 = update
        [Required, Range(1, int.MaxValue)] public int ClientId { get; set; }
        [Required, Range(1, int.MaxValue)] public int ProcessId { get; set; }
        [Required, Range(1, int.MaxValue)] public int ManagerUserId { get; set; }
        [Required, Range(1, int.MaxValue)] public int UserId { get; set; }
    }

}
