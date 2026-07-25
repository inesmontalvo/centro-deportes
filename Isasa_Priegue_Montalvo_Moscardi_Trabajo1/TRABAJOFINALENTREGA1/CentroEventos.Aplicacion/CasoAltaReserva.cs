using System;

namespace CentroEventos.Aplicacion;

public class CasoAltaReserva {
    private IServicioAutorizacion servicio;
    private IRepositorioPersona _repoP;
    private IRepositorioReserva _repoR;
    private IRepositorioEventoDeportivo _repoE;
    private ValidadorReserva vaR;

    public CasoAltaReserva(IServicioAutorizacion s, IRepositorioPersona repoP, IRepositorioReserva repoR, IRepositorioEventoDeportivo repoE, ValidadorReserva va)
    {
        _repoE = repoE;
        _repoP = repoP;
        _repoR = repoR;
        servicio = s;
        vaR = va;
    }
    public void Ejecutar(Reserva r, Usuario? U)
    {
        string mensaje;
        if (U != null)
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.ReservaAlta))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            if (!vaR.ValidarIDPersona(r.PersonaID, _repoP, out mensaje))
            {
                throw new EntidadNotFoundExcepcion(mensaje);
            }
            else if (!vaR.ValidarIDEventoDeportivo(r.EventoDeportivoID, _repoE, out mensaje))
            {
                throw new EntidadNotFoundExcepcion(mensaje);
            }
            else if (!vaR.ValidarLugarDisponible(r.EventoDeportivoID, out mensaje, _repoR, _repoE))
            {
                throw new CupoExcedidoException(mensaje);
            }
            else if (!vaR.ReservaNoDuplicada(r.PersonaID, r.EventoDeportivoID, _repoR, out mensaje))
            {
                throw new DuplicadoException(mensaje);
            }
            else
            {
                _repoR.agregarReserva(r);
            }
        }
    }
}
        
