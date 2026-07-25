using System;

namespace CentroEventos.Aplicacion;

public interface IRepositorioUsuario
{
    public List<EnumerativoPermiso>? getEnumerativos(string email);
    public Usuario? buscarPorEmail(string? email);
    public void agregarUsuario(Usuario U2);
    public void agregarPermiso(string? email, EnumerativoPermiso permiso);
    public void modificarUsuario(string? email, Usuario? usuario);
    public void EliminarUsuario(string? email);

    public void EliminarPermiso(string? email, EnumerativoPermiso e);
    public List<Usuario> listarUsuarios();
}
