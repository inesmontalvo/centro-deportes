using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoModificacionReserva
{
    private IRepositorioReserva _reppoR;
    private IServicioAutorizacion servicio;

    public CasoUsoModificacionReserva(IRepositorioReserva repoR, IServicioAutorizacion s)
    {
        _reppoR = repoR;
        servicio = s;
    }
    public void Ejecutar(Reserva reserva, EstadoEnum estado, Usuario? U)
    {
        string msjerror = "";
        if (U != null) 
        {
            if (!servicio.PoseeElPermiso( U.email, EnumerativoPermiso.ReservaModificacion))
            {
                throw new ValidacionException("El usuario no posee el permiso");
            }
            if (!_reppoR.existeReserva(reserva.id))
            {
                throw new EntidadNotFoundExcepcion(msjerror);
            }
            else _reppoR.modificar(reserva, estado);
        }
    }
}
