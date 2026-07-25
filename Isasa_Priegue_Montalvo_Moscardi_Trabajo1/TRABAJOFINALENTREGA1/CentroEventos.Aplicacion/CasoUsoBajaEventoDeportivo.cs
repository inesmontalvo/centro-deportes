using CentroEventos.Aplicacion;

public class CasoUsoBajaEventoDeportivo
{
    private IRepositorioEventoDeportivo _repoE;
    private IRepositorioReserva _repoR;
    private IServicioAutorizacion _servicio;
    public CasoUsoBajaEventoDeportivo(IRepositorioEventoDeportivo repoE, IRepositorioReserva repoR, IServicioAutorizacion s)
    {
        _repoE = repoE;
        _repoR = repoR;
        _servicio = s;
    }
    public void Ejecutar(int id, Usuario? U)
    {
        string msjerror = "No existe la entidad";
        if (U != null)
        {
            if (!_servicio.PoseeElPermiso(U.email, EnumerativoPermiso.EventoBaja))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            if (!_repoE.buscarID(id))
            {
                throw new EntidadNotFoundExcepcion(msjerror);
            }

            else if (_repoR.existeReservasEnEvento(id))
            {
                throw new OperacionInvalidaException("Hay reservas para este evento");
            }
            else
                _repoE.darDeBaja(id);
        }
    }

}