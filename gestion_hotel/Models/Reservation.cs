using System;
using System.Collections.Generic;

namespace gestion_hotel.Models;

public partial class Reservation
{
    public int IdReservation { get; set; }

    public int IdClient { get; set; }

    public int? IdUtilisateur { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public DateTime DateReservation { get; set; }

    public string Statut { get; set; } = null!;

    public decimal MontantTotal { get; set; }

    public virtual Client IdClientNavigation { get; set; } = null!;

    public virtual Utilisateur? IdUtilisateurNavigation { get; set; }

    public virtual ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

    public virtual ICollection<Chambre> IdChambres { get; set; } = new List<Chambre>();

    public virtual ICollection<SalleReunion> IdSalles { get; set; } = new List<SalleReunion>();
}
