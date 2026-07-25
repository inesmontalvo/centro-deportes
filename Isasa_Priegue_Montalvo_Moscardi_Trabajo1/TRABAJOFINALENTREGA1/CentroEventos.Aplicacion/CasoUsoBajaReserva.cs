using CentroEventos.Aplicacion;

public class CasoUsoBajaReserva
{
    private IRepositorioReserva _reppo;
    private ValidadorReserva validador;
    private IServicioAutorizacion servicio;
    public CasoUsoBajaReserva(IRepositorioReserva repoR, ValidadorReserva va, IServicioAutorizacion s)
    {
        _reppo = repoR;
        validador = va;
        servicio = s;
    }
    public void Ejecutar(int id, Usuario? U){
        string msjerror = "No existe esta entidad";
        if (U != null) //Sabemos que no va a ser null
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.ReservaBaja))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            if (!validador.existeIDReserva(id, _reppo, out msjerror))
            {
                throw new EntidadNotFoundExcepcion(msjerror);
            }
            else
                _reppo.darDeBaja(id);
        }
    }

}