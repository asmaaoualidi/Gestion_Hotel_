using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Client
{
    public int IdClient { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telephone { get; set; }

    public string? Adresse { get; set; }

    public virtual Fidelite? Fidelite { get; set; }

    public virtual ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
