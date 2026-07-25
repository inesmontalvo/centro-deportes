using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoEliminarUsuario
{
    private IRepositorioUsuario _repoU;
    private ValidadorUsuario _va;
    private IServicioAutorizacion _servicioAutorizacion;
    public CasoUsoEliminarUsuario(IRepositorioUsuario repoU, ValidadorUsuario va, IServicioAutorizacion servicioAutorizacion)
    {
        _repoU = repoU;
        _va = va;
        _servicioAutorizacion = servicioAutorizacion;
    }


    public void Ejecutar(string? email, Usuario? usActual)
    {
        if (usActual != null)
        {
            if (!_va.validarEmail(email, _repoU) && _servicioAutorizacion.PoseeElPermiso(usActual.email, EnumerativoPermiso.UsuarioEliminar))
            {
                _repoU.EliminarUsuario(email);
            }
        }
    }

}
