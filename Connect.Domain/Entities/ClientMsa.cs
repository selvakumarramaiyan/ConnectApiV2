using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ClientMsa
    {
    public int MsaId { get; set; }
    public int? ClientId { get; set; }          // CID
    public string? ClientName { get; set; }     // Client
    public string? MsaName { get; set; }        // MSA (original file name)
    public string? MsaPath { get; set; }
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
