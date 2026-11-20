using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public class RoleTypeSaveResponseDto
    {
        public int RoleId { get; set; }
        public bool IsCreated { get; set; }
        public bool IsDuplicate { get; set; }
    }
    public class RoleTypeDeleteResponseDto
    {
        public int RoleId { get; set; }
    }
    public class RoleTypeResponseDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Active { get; set; }
    }
    
}
