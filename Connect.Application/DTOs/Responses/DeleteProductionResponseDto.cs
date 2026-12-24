using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public sealed class DeleteProductionResponseDto
    {
        public int ProductionId { get; set; }
        public bool CanDelete { get; set; }
        public string? Message { get; set; }
    }
}
