using Microsoft.EntityFrameworkCore;
using AviationLogbook.Domain.Entities;

namespace AviationLogbook.Infrastructure.Data;

public class LogbookDbContext : DbContext
{
    public LogbookDbContext(DbContextOptions<LogbookDbContext> options) : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; } = null!;
    public DbSet<Airframe> Airframes { get; set; } = null!;
    public DbSet<Model> Models { get; set; } = null!;
    public DbSet<Manufacturer> Manufacturers { get; set; } = null!;
    public DbSet<Airfield> Airfields { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    public DbSet<Pilot> Pilots { get; set; } = null!;
    public DbSet<Passenger> Passengers { get; set; } = null!;
    public DbSet<Simulator> Simulators { get; set; } = null!;
    public DbSet<SimulatorSession> SimulatorSessions { get; set; } = null!;
    public DbSet<LicenseEndorsement> LicenseEndorsements { get; set; } = null!;
    public DbSet<Difference> Differences { get; set; } = null!;
    public DbSet<Powerplant> Powerplants { get; set; } = null!;
    public DbSet<CrewComposition> CrewCompositions { get; set; } = null!;
    public DbSet<FlightHours> FlightHours { get; set; } = null!;
    public DbSet<Document> Documents { get; set; } = null!;
    public DbSet<AirframeDocument> AirframeDocuments { get; set; } = null!;
    public DbSet<ModelDocument> ModelDocuments { get; set; } = null!;
    public DbSet<SimSession> SimSessions { get; set; } = null!;
    public DbSet<LogbookGlobalSettings> LogbookGlobalSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogbookDbContext).Assembly);

        // Configure Flight relationships to avoid conflicts
        modelBuilder.Entity<Flight>()
            .HasOne(f => f.From)
            .WithMany(a => a.FlightsFrom)
            .HasForeignKey(f => f.FromId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.To)
            .WithMany(a => a.FlightsTo)
            .HasForeignKey(f => f.ToId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.PICContact)
            .WithMany(p => p.FlightsAsPIC)
            .HasForeignKey(f => f.PICContactId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.CopilotContact)
            .WithMany(p => p.FlightsAsCopilot)
            .HasForeignKey(f => f.CopilotContactId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.Pilot3Contact)
            .WithMany(p => p.FlightsAsPilot3)
            .HasForeignKey(f => f.Pilot3ContactId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure unique constraints
        modelBuilder.Entity<Airframe>()
            .HasIndex(a => a.Registration)
            .IsUnique();

        modelBuilder.Entity<Airfield>()
            .HasIndex(a => a.IcaoCode)
            .IsUnique();

        modelBuilder.Entity<Airfield>()
            .HasIndex(a => a.IataCode)
            .IsUnique();

        // Configure string lengths
        modelBuilder.Entity<Flight>()
            .Property(f => f.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Flight>()
            .Property(f => f.FlightNumber)
            .HasMaxLength(100);

        modelBuilder.Entity<Airframe>()
            .Property(a => a.Registration)
            .HasMaxLength(100);

        modelBuilder.Entity<Model>()
            .Property(m => m.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Model>()
            .Property(m => m.DisplayAs)
            .HasMaxLength(100);

        modelBuilder.Entity<Manufacturer>()
            .Property(m => m.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Airfield>()
            .Property(a => a.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Airfield>()
            .Property(a => a.IcaoCode)
            .HasMaxLength(4);

        modelBuilder.Entity<Airfield>()
            .Property(a => a.IataCode)
            .HasMaxLength(3);

        modelBuilder.Entity<Country>()
            .Property(c => c.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Pilot>()
            .Property(p => p.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Pilot>()
            .Property(p => p.FirstName)
            .HasMaxLength(50);

        modelBuilder.Entity<Pilot>()
            .Property(p => p.LastName)
            .HasMaxLength(50);

        modelBuilder.Entity<Pilot>()
            .Property(p => p.EmailAddress)
            .HasMaxLength(100);

        // Configure table names to match the requirements
        modelBuilder.Entity<Flight>().ToTable("lar_flight");
        modelBuilder.Entity<Airframe>().ToTable("lar_airframe");
        modelBuilder.Entity<Model>().ToTable("lar_model");
        modelBuilder.Entity<Manufacturer>().ToTable("lar_manufacturer");
        modelBuilder.Entity<Airfield>().ToTable("lar_airfield");
        modelBuilder.Entity<Country>().ToTable("lar_country");
        modelBuilder.Entity<Pilot>().ToTable("lar_pilot");
        modelBuilder.Entity<Passenger>().ToTable("lar_passenger");
        modelBuilder.Entity<Simulator>().ToTable("lar_simulator");
        modelBuilder.Entity<SimulatorSession>().ToTable("lar_simulatorsession");
        modelBuilder.Entity<LicenseEndorsement>().ToTable("lar_licenseendorsement");
        modelBuilder.Entity<Difference>().ToTable("lar_difference");
        modelBuilder.Entity<Powerplant>().ToTable("lar_powerplant");
        modelBuilder.Entity<CrewComposition>().ToTable("lar_crewcomposition");
        modelBuilder.Entity<FlightHours>().ToTable("lar_flighthours");
        modelBuilder.Entity<Document>().ToTable("lar_document");
        modelBuilder.Entity<AirframeDocument>().ToTable("lar_airframedocument");
        modelBuilder.Entity<ModelDocument>().ToTable("lar_modeldocument");
        modelBuilder.Entity<SimSession>().ToTable("lar_simsession");
        modelBuilder.Entity<LogbookGlobalSettings>().ToTable("lar_logbookglobalsettings");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=AviationLogbook.db");
        }
    }
}