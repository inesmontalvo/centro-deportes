using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoEliminarPermiso
{

    private IRepositorioUsuario _repoU;
    private ValidadorUsuario _va;
    private IServicioAutorizacion _servicioAutorizacion;

    public CasoUsoEliminarPermiso(IRepositorioUsuario repoU, ValidadorUsuario va, IServicioAutorizacion servicio)
    {
        _repoU = repoU;
        _va = va;
        _servicioAutorizacion = servicio;
    }
    public void Ejecutar(string? email, EnumerativoPermiso e, Usuario? Us)
    {
        if (Us != null)
        {
            if (!_va.validarEmail(email, _repoU) && _servicioAutorizacion.PoseeElPermiso(Us.email, EnumerativoPermiso.UsuarioModificar))
            {
                _repoU.EliminarPermiso(email, e);
            }
        }

        
    }

}
