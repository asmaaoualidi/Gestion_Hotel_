using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace gestion_hotel.Models;

public partial class GestionHotelDbContext : DbContext
{
    public GestionHotelDbContext()
    {
    }

    public GestionHotelDbContext(DbContextOptions<GestionHotelDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chambre> Chambres { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Fidelite> Fidelites { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<Paiement> Paiements { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<ReservationService> ReservationServices { get; set; }

    public virtual DbSet<SalleReunion> SalleReunions { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GestionHotelDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chambre>(entity =>
        {
            entity.HasKey(e => e.IdChambre);

            entity.ToTable("Chambre");

            entity.HasIndex(e => e.Numero, "UQ_Chambre_Numero").IsUnique();

            entity.Property(e => e.IdChambre).HasColumnName("idChambre");
            entity.Property(e => e.Capacite).HasColumnName("capacite");
            entity.Property(e => e.Etat)
                .HasMaxLength(40)
                .HasColumnName("etat");
            entity.Property(e => e.Numero)
                .HasMaxLength(30)
                .HasColumnName("numero");
            entity.Property(e => e.Prix)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prix");
            entity.Property(e => e.Type)
                .HasMaxLength(60)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient);

            entity.ToTable("Client");

            entity.HasIndex(e => e.Email, "UQ_Client_Email").IsUnique();

            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.Adresse)
                .HasMaxLength(250)
                .HasColumnName("adresse");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Nom)
                .HasMaxLength(120)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(120)
                .HasColumnName("prenom");
            entity.Property(e => e.Telephone)
                .HasMaxLength(30)
                .HasColumnName("telephone");
        });

        modelBuilder.Entity<Fidelite>(entity =>
        {
            entity.HasKey(e => e.IdFidelite);

            entity.ToTable("Fidelite");

            entity.HasIndex(e => e.IdClient, "UQ_Fidelite_Client").IsUnique();

            entity.Property(e => e.IdFidelite).HasColumnName("idFidelite");
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.Niveau)
                .HasMaxLength(50)
                .HasDefaultValue("Standard", "DF_Fidelite_Niveau")
                .HasColumnName("niveau");
            entity.Property(e => e.Points).HasColumnName("points");

            entity.HasOne(d => d.IdClientNavigation).WithOne(p => p.Fidelite)
                .HasForeignKey<Fidelite>(d => d.IdClient)
                .HasConstraintName("FK_Fidelite_Client");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.IdMaintenance);

            entity.ToTable("Maintenance");

            entity.Property(e => e.IdMaintenance).HasColumnName("idMaintenance");
            entity.Property(e => e.DateIntervention).HasColumnName("dateIntervention");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.IdChambre).HasColumnName("idChambre");
            entity.Property(e => e.Statut)
                .HasMaxLength(40)
                .HasColumnName("statut");

            entity.HasOne(d => d.IdChambreNavigation).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.IdChambre)
                .HasConstraintName("FK_Maintenance_Chambre");
        });

        modelBuilder.Entity<Paiement>(entity =>
        {
            entity.HasKey(e => e.IdPaiement);

            entity.ToTable("Paiement");

            entity.Property(e => e.IdPaiement).HasColumnName("idPaiement");
            entity.Property(e => e.DatePaiement)
                .HasDefaultValueSql("(sysdatetime())", "DF_Paiement_DatePaiement")
                .HasColumnName("datePaiement");
            entity.Property(e => e.IdReservation).HasColumnName("idReservation");
            entity.Property(e => e.ModePaiement)
                .HasMaxLength(50)
                .HasColumnName("modePaiement");
            entity.Property(e => e.Montant)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("montant");
            entity.Property(e => e.Statut)
                .HasMaxLength(40)
                .HasColumnName("statut");

            entity.HasOne(d => d.IdReservationNavigation).WithMany(p => p.Paiements)
                .HasForeignKey(d => d.IdReservation)
                .HasConstraintName("FK_Paiement_Reservation");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.IdReservation);

            entity.ToTable("Reservation");

            entity.Property(e => e.IdReservation).HasColumnName("idReservation");
            entity.Property(e => e.DateDebut).HasColumnName("dateDebut");
            entity.Property(e => e.DateFin).HasColumnName("dateFin");
            entity.Property(e => e.DateReservation)
                .HasDefaultValueSql("(sysdatetime())", "DF_Reservation_DateReservation")
                .HasColumnName("dateReservation");
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.MontantTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("montantTotal");
            entity.Property(e => e.Statut)
                .HasMaxLength(40)
                .HasColumnName("statut");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservation_Client");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.IdUtilisateur)
                .HasConstraintName("FK_Reservation_Utilisateur");

            entity.HasMany(d => d.IdChambres).WithMany(p => p.IdReservations)
                .UsingEntity<Dictionary<string, object>>(
                    "ReservationChambre",
                    r => r.HasOne<Chambre>().WithMany()
                        .HasForeignKey("IdChambre")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ReservationChambre_Chambre"),
                    l => l.HasOne<Reservation>().WithMany()
                        .HasForeignKey("IdReservation")
                        .HasConstraintName("FK_ReservationChambre_Reservation"),
                    j =>
                    {
                        j.HasKey("IdReservation", "IdChambre");
                        j.ToTable("ReservationChambre");
                        j.IndexerProperty<int>("IdReservation").HasColumnName("idReservation");
                        j.IndexerProperty<int>("IdChambre").HasColumnName("idChambre");
                    });

            entity.HasMany(d => d.IdSalles).WithMany(p => p.IdReservations)
                .UsingEntity<Dictionary<string, object>>(
                    "ReservationSalleReunion",
                    r => r.HasOne<SalleReunion>().WithMany()
                        .HasForeignKey("IdSalle")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ReservationSalleReunion_SalleReunion"),
                    l => l.HasOne<Reservation>().WithMany()
                        .HasForeignKey("IdReservation")
                        .HasConstraintName("FK_ReservationSalleReunion_Reservation"),
                    j =>
                    {
                        j.HasKey("IdReservation", "IdSalle");
                        j.ToTable("ReservationSalleReunion");
                        j.IndexerProperty<int>("IdReservation").HasColumnName("idReservation");
                        j.IndexerProperty<int>("IdSalle").HasColumnName("idSalle");
                    });
        });

        modelBuilder.Entity<ReservationService>(entity =>
        {
            entity.HasKey(e => e.IdReservationService);

            entity.ToTable("ReservationService");

            entity.Property(e => e.IdReservationService).HasColumnName("idReservationService");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Heure).HasColumnName("heure");
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.IdService).HasColumnName("idService");
            entity.Property(e => e.Quantite)
                .HasDefaultValue(1, "DF_ReservationService_Quantite")
                .HasColumnName("quantite");
            entity.Property(e => e.Statut)
                .HasMaxLength(40)
                .HasColumnName("statut");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.ReservationServices)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReservationService_Client");

            entity.HasOne(d => d.IdServiceNavigation).WithMany(p => p.ReservationServices)
                .HasForeignKey(d => d.IdService)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReservationService_Service");
        });

        modelBuilder.Entity<SalleReunion>(entity =>
        {
            entity.HasKey(e => e.IdSalle);

            entity.ToTable("SalleReunion");

            entity.Property(e => e.IdSalle).HasColumnName("idSalle");
            entity.Property(e => e.Capacite).HasColumnName("capacite");
            entity.Property(e => e.Nom)
                .HasMaxLength(120)
                .HasColumnName("nom");
            entity.Property(e => e.Prix)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prix");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.IdService);

            entity.ToTable("Service");

            entity.Property(e => e.IdService).HasColumnName("idService");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.Disponibilite)
                .HasDefaultValue(true, "DF_Service_Disponibilite")
                .HasColumnName("disponibilite");
            entity.Property(e => e.Nom)
                .HasMaxLength(120)
                .HasColumnName("nom");
            entity.Property(e => e.Prix)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prix");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.IdUtilisateur);

            entity.ToTable("Utilisateur");

            entity.HasIndex(e => e.Email, "UQ_Utilisateur_Email").IsUnique();

            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("motDePasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(120)
                .HasColumnName("nom");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
