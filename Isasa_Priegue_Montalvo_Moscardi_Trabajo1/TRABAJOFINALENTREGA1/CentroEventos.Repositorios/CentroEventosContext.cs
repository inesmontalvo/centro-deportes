using System;
using CentroEventos.Aplicacion;
using Microsoft.EntityFrameworkCore;

namespace CentroEventos.Repositorios;

public class CentroEventosContext : DbContext
{
#nullable disable
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Usuario> Usuarios{ get; set; }
    public DbSet<EventoDeportivo> EventoDeportivo { get; set; }

    public DbSet<Reserva> Reservas { get; set; }
#nullable restore
    public CentroEventosContext()
    {
    
}
    public CentroEventosContext(DbContextOptions<CentroEventosContext> options)
    :base(options)
    {
}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventoDeportivo>()
            .HasKey(e => e.id);

        modelBuilder.Entity<EventoDeportivo>()
            .Property(e => e.id)
            .ValueGeneratedOnAdd();


        modelBuilder.Entity<Persona>()
    .HasKey(e => e.id);

        modelBuilder.Entity<Persona>()
            .Property(e => e.id)
            .ValueGeneratedOnAdd();


        modelBuilder.Entity<Reserva>()
    .HasKey(e => e.id);

        modelBuilder.Entity<Reserva>()
            .Property(e => e.id)
            .ValueGeneratedOnAdd();
        modelBuilder.Entity<Usuario>()
            .HasKey(e => e.email);
}


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("data source=CentroEventos.db");
    }

    public static void Inicializar()
    {
        using var context = new CentroEventosContext();
        context.Database.EnsureCreated();
        var conexion = context.Database.GetDbConnection();
        conexion.Open();
        using (var command = conexion.CreateCommand())
        {
            command.CommandText = "PRAGMA journal_mode=DELETE;";
            command.ExecuteNonQuery();
        }

    }
}
