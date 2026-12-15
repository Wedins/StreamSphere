using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Series
{
    public int SeriesId { get; set; }

    public string Title { get; set; } = null!;

    public int ReleaseDate { get; set; }

    public decimal Rating { get; set; }

    public string Episodes { get; set; } = null!;

    public int GenreId { get; set; }

    public int? ActorId { get; set; }

    public virtual Actor? Actor { get; set; }

    public virtual Genre Genre { get; set; } = null!;
}
