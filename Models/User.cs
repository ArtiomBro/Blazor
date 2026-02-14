using System;
using System.Collections.Generic;

namespace Map_interr.Models;

public partial class User
{
    public int id_user { get; set; }

    public string login_user { get; set; } = null!;

    public string password_user { get; set; } = null!;

    public string mail_user { get; set; } = null!;
}
