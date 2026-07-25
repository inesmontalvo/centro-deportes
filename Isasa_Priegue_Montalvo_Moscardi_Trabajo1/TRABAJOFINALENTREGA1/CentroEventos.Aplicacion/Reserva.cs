using System;

namespace CentroEventos.Aplicacion;

public class Reserva
{
    public int id{get;}
    public int PersonaID{get; set;}
    public int EventoDeportivoID{get; set;}
    public DateTime FechaAltaReserva{get; set;}
    public EstadoEnum EstadoAsistencia{get; set;}
    public Reserva(int id)
    {
        this.id = id;
    }
    public Reserva()
    {
        
    }
    public Reserva(int id, int PersonaID, int EventoDeportivoID, DateTime FechaAltaReserva, EstadoEnum EstadoAsistencia)
    {
        this.id = id;
        this.PersonaID = PersonaID;
        this.EventoDeportivoID = EventoDeportivoID;
        this.FechaAltaReserva = FechaAltaReserva;
        this.EstadoAsistencia = EstadoAsistencia;
    }
    public Reserva(int PersonaIDR, int EventoDeportivoIDR, DateTime F, EstadoEnum E)
    {
        PersonaID = PersonaIDR;
        EventoDeportivoID = EventoDeportivoIDR;
        FechaAltaReserva = F;
        EstadoAsistencia = E;
    }
    public override string ToString()
    {
        return $"Evento reservado {EventoDeportivoID}- ID Reserva {id}- ID de la persona {PersonaID}-Fecha de inscripcion {FechaAltaReserva}-Estado{EstadoAsistencia}";
    }
}
