using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class SalleReunion
{
    public int IdSalle { get; set; }

    public string Nom { get; set; } = null!;

    public int Capacite { get; set; }

    public decimal Prix { get; set; }

    public virtual ICollection<Reservation> IdReservations { get; set; } = new List<Reservation>();
}
