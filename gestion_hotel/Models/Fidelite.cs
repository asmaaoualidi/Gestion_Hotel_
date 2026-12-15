using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Fidelite
{
    public int IdFidelite { get; set; }

    public int IdClient { get; set; }

    public int Points { get; set; }

    public string Niveau { get; set; } = null!;

    public virtual Client IdClientNavigation { get; set; } = null!;
}
