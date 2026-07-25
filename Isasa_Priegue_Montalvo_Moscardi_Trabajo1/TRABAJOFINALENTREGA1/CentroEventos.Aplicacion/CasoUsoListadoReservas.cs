using System;

namespace CentroEventos.Aplicacion;


public class CasoUsoListadoReservas
{

    private IRepositorioReserva _repo;

    public CasoUsoListadoReservas(IRepositorioReserva repo)
    {
        _repo = repo;
    }

    public List<Reserva> Ejecutar()
    {
        return _repo.GetTodasLasReservas();
    }

}

