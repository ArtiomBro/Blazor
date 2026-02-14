using System;
using System.Collections.Generic;

namespace Map_interr.Models;

public partial class Event
{
    public int id_event { get; set; }

    public DateOnly data { get; set; }

    public string citate { get; set; } = null!;

    public string place { get; set; } = null!;

    public int Map_id_map { get; set; }

    public int Kategory_id_kategory { get; set; }

    public virtual Kategory Kategory_id_kategoryNavigation { get; set; } = null!;

    public virtual Map Map_id_mapNavigation { get; set; } = null!;
}
