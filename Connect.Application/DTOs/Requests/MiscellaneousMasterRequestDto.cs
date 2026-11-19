using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class MiscellaneousMasterRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Miscellaneous ID.")]
        public int MiscellaneousId { get; set; }    // 0 = add, > 0 = update

        [Required(ErrorMessage = "Master Type is required.")]
        [StringLength(100, ErrorMessage = "Master Type cannot exceed 100 characters.")]
        public string MasterType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Master Code is required.")]
        [StringLength(50, ErrorMessage = "Master Code cannot exceed 50 characters.")]
        public string MasterCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Master Name is required.")]
        [StringLength(200, ErrorMessage = "Master Name cannot exceed 200 characters.")]
        public string MasterName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Display Order cannot be negative.")]
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;  // new items are active unless sent otherwise
    }

  
}
