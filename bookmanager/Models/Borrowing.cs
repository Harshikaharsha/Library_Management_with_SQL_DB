using System;
using System.Collections.Generic;

namespace bookmanager.Models;

public partial class Borrowing
{
    public int BorrowingId { get; set; }

    public int UserId { get; set; }

    public string IsbnNumber { get; set; } = null!;

    public DateTime? BorrowedDate { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public virtual Publication IsbnNumberNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
