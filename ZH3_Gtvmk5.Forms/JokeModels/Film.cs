using System;
using System.Collections.Generic;

namespace ZH3_Gtvmk5.Forms.JokeModels;

public partial class Film
{
    public int FilmId { get; set; }

    public string Title { get; set; } = null!;

    public int ReleaseYear { get; set; }

    public string Genre { get; set; } = null!;

    public bool IsAvailable { get; set; }
}
