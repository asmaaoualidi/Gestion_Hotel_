using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class ReservationService
{
    public int IdReservationService { get; set; }

    public int IdClient { get; set; }

    public int IdService { get; set; }

    public DateTime Date { get; set; }

    public TimeOnly Heure { get; set; }

    public string Statut { get; set; } = null!;

    public int Quantite { get; set; }

    public virtual Client IdClientNavigation { get; set; } = null!;

    public virtual Service IdServiceNavigation { get; set; } = null!;
}
