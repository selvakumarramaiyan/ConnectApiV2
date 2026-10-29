using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Domain.Entities
{
    public class UserProcessAssignment
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmpID { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string UserID { get; set; } = string.Empty;

        public int ClientID { get; set; }

        [Required]
        [MaxLength(200)]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        public string ProcessAssigned { get; set; } = string.Empty;

        public bool Active { get; set; } = true;

        public DateTime? CreatedDate { get; set; }

        [MaxLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(50)]
        public string? UpdatedBy { get; set; }
    }
}
