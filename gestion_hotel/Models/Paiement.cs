using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Paiement
{
    public int IdPaiement { get; set; }

    public int IdReservation { get; set; }

    public DateTime DatePaiement { get; set; }

    public decimal Montant { get; set; }

    public string ModePaiement { get; set; } = null!;

    public string Statut { get; set; } = null!;

    public virtual Reservation IdReservationNavigation { get; set; } = null!;
}
