using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Service
{
    public int IdService { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Prix { get; set; }

    public bool Disponibilite { get; set; }

    public virtual ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>();
}
