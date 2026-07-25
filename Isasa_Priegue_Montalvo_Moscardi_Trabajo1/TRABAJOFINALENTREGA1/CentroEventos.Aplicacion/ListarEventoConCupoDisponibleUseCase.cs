using System;

namespace CentroEventos.Aplicacion;

public class ListarEventoConCupoDisponibleUseCase
{
    private IRepositorioEventoDeportivo _reppoE;
    private IRepositorioReserva _reppoR;

    public ListarEventoConCupoDisponibleUseCase(IRepositorioEventoDeportivo repoE, IRepositorioReserva reserva)
    {
        _reppoE = repoE;
        _reppoR= reserva;
    }
    public List<EventoDeportivo> Ejecutar()
    {
        List<EventoDeportivo> lista = new List<EventoDeportivo>();
        List<EventoDeportivo> resul = new List<EventoDeportivo>();

        lista = _reppoE.buscarEventosFuturos();
        foreach (EventoDeportivo e in lista)
        {
            if (_reppoR.tieneCupos(e.id, e.cupomaximo))
            {
                resul.Add(e);
            }
        }
        return resul;
    }
}
