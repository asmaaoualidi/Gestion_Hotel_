using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Chambre
{
    public int IdChambre { get; set; }

    public string Numero { get; set; } = null!;

    public string Type { get; set; } = null!;

    public int Capacite { get; set; }

    public decimal Prix { get; set; }

    public string Etat { get; set; } = null!;

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual ICollection<Reservation> IdReservations { get; set; } = new List<Reservation>();
}
