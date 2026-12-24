using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests;

public sealed class ProcessHierarchyRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? ClientId { get; set; }
}