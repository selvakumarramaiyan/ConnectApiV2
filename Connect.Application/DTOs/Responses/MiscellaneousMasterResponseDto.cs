using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class MiscellaneousMasterSaveResponseDto
    {
        public int MiscellaneousId { get; set; }
        public bool IsCreated { get; set; }
        public bool IsDuplicate { get; set; }
    }

    public class MiscellaneousMasterDeleteResponseDto
    {
        public int MiscellaneousId { get; set; }
    }

    public class MiscellaneousMasterResponseDto
    {
        public int MiscellaneousId { get; set; }
        public string MasterType { get; set; } = string.Empty;
        public string MasterCode { get; set; } = string.Empty;
        public string MasterName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
