using System;
using System.Collections.Generic;

namespace Hotelmanagement.Domain.Entities;

public partial class EmailVerification : BaseEntity
{
    public int UserId { get; set; }
    public string VerificationCode { get; set; } = null!;
    public bool? Verified { get; set; }
    public int? Duration { get; set; }


    public virtual User? CreatedByNavigation { get; set; }
    public virtual User User { get; set; } = null!;

}
