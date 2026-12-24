using System.ComponentModel.DataAnnotations;

public sealed class DeleteProductionRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? ClientId { get; set; }
}