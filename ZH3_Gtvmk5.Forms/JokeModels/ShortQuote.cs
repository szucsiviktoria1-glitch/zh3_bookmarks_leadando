using System;
using System.Collections.Generic;

namespace ZH3_Gtvmk5.Forms.JokeModels;

public partial class ShortQuote
{
    public int QuoteId { get; set; }

    public string Quote { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string Category { get; set; } = null!;

    public bool IsFamous { get; set; }

    public int? Year { get; set; }
}
