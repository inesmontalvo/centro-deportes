using System;

namespace CentroEventos.Aplicacion;

public interface IRepositorioReserva
{
    public bool YaReservo(int idPersona, int idEventoDeportivo);
    public int contarReservas(int EventoDeportivoID);

    public bool tieneReservas(int idPersona);
    public void agregarReserva(Reserva r);
    public bool tieneCupos(int ID, int cupos);

    public bool existeReserva(int idReserva);

    public void darDeBaja(int id);
    public List<Reserva> GetTodasLasReservas();
    public void modificar(Reserva r, EstadoEnum estado);
    public List<int> PersonasConReservasEnEventoPresentes(int idDeEvento);
     public bool existeReservasEnEvento(int id);
}
