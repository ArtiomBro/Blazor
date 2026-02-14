using System;
using System.Collections.Generic;

namespace Map_interr.Models;

public partial class Map
{
    public int id_map { get; set; }

    public string name_map { get; set; } = null!;

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}
