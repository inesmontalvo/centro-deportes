using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoModificarUsuario
{
    private ValidadorUsuario validador;
    private IRepositorioUsuario repoU;
    private IServicioAutorizacion _s;
    public CasoUsoModificarUsuario(ValidadorUsuario validador, IRepositorioUsuario repoU, IServicioAutorizacion s) {
        this.validador = validador;
        this.repoU = repoU;
        this._s = s;
    }
    public void modificarUsuario(string? email, Usuario? usuario, Usuario? logeado)
    {
        if (logeado != null && logeado.listaPermisos != null)
        {
            if (validador.validarEmail(email, repoU))
            {
                throw new EntidadNotFoundExcepcion("El email no existe");
            }
            if (email != null && !email.Equals(logeado.email))
            {
                if (!_s.PoseeElPermiso( logeado.email, EnumerativoPermiso.UsuarioModificar))
                {
                    throw new FalloAutorizacionException("no posee el permiso");
                }
            }
        repoU.modificarUsuario(email, usuario);
        }
    }
}
