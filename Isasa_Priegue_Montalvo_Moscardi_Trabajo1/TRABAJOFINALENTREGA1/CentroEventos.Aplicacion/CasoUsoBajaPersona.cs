using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoBajaPersona
{
    private IRepositorioEventoDeportivo _repoE;
    private IRepositorioPersona _repoP;
    private IRepositorioReserva _repoR;
    private IServicioAutorizacion servicio;
    public CasoUsoBajaPersona(IRepositorioPersona repoP, IRepositorioEventoDeportivo repoE
                          , IRepositorioReserva repoR, IServicioAutorizacion s)
    {
        _repoR = repoR;
        _repoE = repoE;
        _repoP = repoP;
        servicio = s;
    }
    public void Ejecutar(int idPersona, Usuario? U)
    {
        string msjerror = "Operacion Invalida";
        if (U != null)
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.UsuarioBaja))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            if (_repoE.EsResponsable(idPersona))
            {
                throw new OperacionInvalidaException(msjerror);
            }
            else if (_repoR.tieneReservas(idPersona))
            {
                throw new OperacionInvalidaException(msjerror);
            }
            else if (!_repoP.buscarID(idPersona))
            {
                msjerror = "No existe la Persona";
                throw new EntidadNotFoundExcepcion(msjerror);
            }
            else
            {
                _repoP.Eliminar(idPersona);
            }
        }
    }

}
