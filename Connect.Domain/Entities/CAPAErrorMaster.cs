using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class CAPAErrorMaster
    {
        public int ErrorId { get; set; }

        public string ErrorName { get; set; } = string.Empty;

        public int? ParentErrorId { get; set; }

        public int SortOrder { get; set; }

        public bool Active { get; set; }

        public DateTime CreatedDate { get; set; }

        // Self-referencing relationship
        public CAPAErrorMaster? ParentError { get; set; }

        public ICollection<CAPAErrorMaster> ChildErrors { get; set; }
            = new List<CAPAErrorMaster>();
    }
}
