using System;
using System.Collections.Generic;

namespace Map_interr.Models;

public partial class Kategory
{
    public int id_kategory { get; set; }

    public string name_kategory { get; set; } = null!;

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}
