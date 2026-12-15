using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Genre
{
    public int GenreId { get; set; }

    public string Category { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();

    public virtual ICollection<Series> Series { get; set; } = new List<Series>();
}
