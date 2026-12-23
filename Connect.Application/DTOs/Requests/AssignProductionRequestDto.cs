using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests;

public sealed class AssignProductionRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? ClientId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? AssignedToUserId { get; set; }
}
