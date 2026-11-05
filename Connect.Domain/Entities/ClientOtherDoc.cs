using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ClientOtherDoc
    {
        public int OdsId { get; set; }
        public int? ClientId { get; set; }            // CID
        public string? ClientName { get; set; }       // Client
        public string? OtherDocsName { get; set; }    // OtherDocs (original file name)
        public string? OtherDocsPath { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? TermDate { get; set; }
        public int? Active { get; set; }
    }
}
