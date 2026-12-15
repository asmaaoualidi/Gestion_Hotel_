using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Maintenance
{
    public int IdMaintenance { get; set; }

    public int IdChambre { get; set; }

    public DateTime DateIntervention { get; set; }

    public string Description { get; set; } = null!;

    public string Statut { get; set; } = null!;

    public virtual Chambre IdChambreNavigation { get; set; } = null!;
}
