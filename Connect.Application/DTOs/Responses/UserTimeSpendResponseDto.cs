using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public class UserTimeSpendResponseDto
    {
        public int UniqueId { get; set; }
        public int? VId { get; set; }
        public int? UserId { get; set; }
        public string? Training { get; set; }
        public string? Module { get; set; }
        public string? SubModule { get; set; }
        public string? SubProcess { get; set; }
        public int? ParentId { get; set; }
        public DateTime? VideoLastDate { get; set; }
        public TimeSpan? VideoTimeSpend { get; set; }
        public DateTime? TestLastDate { get; set; }
        public TimeSpan? TestTimeSpend { get; set; }
        public TimeSpan? TotalTimeSpend { get; set; }
        public int? Active { get; set; }
    }
}
