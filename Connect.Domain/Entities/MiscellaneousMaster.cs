using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Connect.Domain.Entities
{
    public class MiscellaneousMaster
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
