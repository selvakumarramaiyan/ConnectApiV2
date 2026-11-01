using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ReportingManagerMaster
    {
        public int UID { get; set; } // Replace with the actual primary key column
        public int UserID { get; set; }
        public int Reporting_manager { get; set; }
        public bool Active { get; set; }
    }
}
