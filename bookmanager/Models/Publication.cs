using System;
using System.Collections.Generic;

namespace bookmanager.Models;

public partial class Publication
{
    public string IsbnNumber { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
