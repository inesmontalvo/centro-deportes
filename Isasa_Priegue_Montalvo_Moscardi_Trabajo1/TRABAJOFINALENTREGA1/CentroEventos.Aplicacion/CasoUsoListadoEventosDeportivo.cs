using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoListadoEventosDeportivo
{
    private IRepositorioEventoDeportivo _repoE;
    public CasoUsoListadoEventosDeportivo(IRepositorioEventoDeportivo evento)
    {
        _repoE = evento;
    }
    public List<EventoDeportivo> Ejectuar()
    {
        return _repoE.getTodosLosEventos();

    }
}
