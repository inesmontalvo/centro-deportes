using System;

namespace CentroEventos.Aplicacion;

public interface IRepositorioEventoDeportivo
{
    public bool buscarID(int id);
    public int preguntarCupoMaximo(int EventoDeportivoID);

    public bool EsResponsable(int idPersona);
    public void agregarEvento(EventoDeportivo evento);

    public List<EventoDeportivo> buscarEventosFuturos();

    public void darDeBaja(int id);
    public void modificarEventoDeportivo(EventoDeportivo evento, int id);
    public List<EventoDeportivo> getTodosLosEventos();
    public EventoDeportivo? buscarYRetornarEvento(int id);
}
