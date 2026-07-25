using System;
using System.ComponentModel.DataAnnotations;

namespace CentroEventos.Aplicacion;

public class ServicioAutorizacion : IServicioAutorizacion
{
    private IRepositorioUsuario _repo;

    public ServicioAutorizacion(IRepositorioUsuario r)
    {
        this._repo = r;
    }
    public bool PoseeElPermiso(string? email, EnumerativoPermiso e)
    {
        var usuario = _repo.buscarPorEmail(email);
        if (usuario == null )
            return false;
        if (usuario.listaPermisos == null)
            return false;
        return usuario.listaPermisos.Contains(e);
    }
}
