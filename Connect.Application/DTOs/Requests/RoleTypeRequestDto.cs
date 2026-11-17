using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class RoleTypeRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Role ID.")]
        public int RoleId { get; set; }             // 0 = add, > 0 = update

        [Required(ErrorMessage = "Role Name is required.")]
        [StringLength(200, ErrorMessage = "Role Name cannot exceed 200 characters.")]
        public string RoleName { get; set; } = string.Empty;

        [Range(0, 1, ErrorMessage = "Active must be 0 or 1.")]
        public int Active { get; set; } = 1;

    }

}
