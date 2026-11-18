using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Connect.Domain.Entities
{
    [Table("Tbl_Account_Lockout_Dig", Schema = "Conn")]
    public class AccountLockout
    {
        [Key, Column("Lockout_ID")] public int LockoutId { get; set; }
        [Column("User_ID")] public int UserId { get; set; }
        [Column("Failed_Attempts")] public int FailedAttempts { get; set; }
        [Column("Is_Locked")] public bool IsLocked { get; set; }
        [Column("Locked_On")] public DateTime? LockedOn { get; set; }
        [Column("Last_Failed_On")] public DateTime? LastFailedOn { get; set; }
        [Column("Unlocked_On")] public DateTime? UnlockedOn { get; set; }
    }
}
