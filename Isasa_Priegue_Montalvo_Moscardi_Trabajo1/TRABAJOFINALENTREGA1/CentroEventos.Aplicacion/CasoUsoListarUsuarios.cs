using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoListarUsuarios
{
    private IServicioAutorizacion _s;
    private IRepositorioUsuario _repo;
    public CasoUsoListarUsuarios(IServicioAutorizacion s, IRepositorioUsuario repo) {
        this._s = s;
        _repo = repo;
    }

    public List<Usuario> Ejecutar(string? email, List<EnumerativoPermiso> lista)
    {
        if (!_s.PoseeElPermiso(email, EnumerativoPermiso.UsuarioListar))
        {
            throw new ValidacionException("No posee el permiso para listar usuarios");
        }
        else
        {
            return _repo.listarUsuarios();
        }
    }
}
