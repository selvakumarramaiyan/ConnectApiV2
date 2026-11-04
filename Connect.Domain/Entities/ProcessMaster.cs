using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ProcessMaster
    {
        public int Id { get; set; }
        public string ProcessName { get; set; } = string.Empty;   // column: Process
        public int Active { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
