using System;
using System.Collections.Generic;

namespace BandForms.BookModels;

public partial class Bookmark
{
    public int BookmarkId { get; set; }

    public string Title { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? CreatedAt { get; set; }
}
