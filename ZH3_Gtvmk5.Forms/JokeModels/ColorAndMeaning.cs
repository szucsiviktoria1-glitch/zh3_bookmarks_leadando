using System;
using System.Collections.Generic;

namespace ZH3_Gtvmk5.Forms.JokeModels;

public partial class ColorAndMeaning
{
    public int ColorId { get; set; }

    public string Color { get; set; } = null!;

    public string Culture { get; set; } = null!;

    public string Meaning { get; set; } = null!;

    public bool IsPositive { get; set; }
}
