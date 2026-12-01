using System;
using System.Collections.Generic;

namespace ZH3_Gtvmk5.Forms.JokeModels;

public partial class Bookmark
{
    public int BookmarkId { get; set; }

    public string Title { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? CreatedAt { get; set; }
}
