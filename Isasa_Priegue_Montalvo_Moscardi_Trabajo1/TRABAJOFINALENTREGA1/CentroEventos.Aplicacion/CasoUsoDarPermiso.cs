using System;
using System.Runtime.InteropServices;

namespace CentroEventos.Aplicacion;

public class CasoUsoDarPermiso
{
    private ValidadorUsuario validador;
    private IRepositorioUsuario repoU;
    public CasoUsoDarPermiso(ValidadorUsuario validador, IRepositorioUsuario repoU)
    {
        this.validador = validador;
        this.repoU = repoU;
    }
    public void darPermiso(string? email, EnumerativoPermiso permiso)
    {
        if (validador.validarEmail(email, repoU))
        {
            throw new EntidadNotFoundExcepcion("el usuario no existe");
        }
        var usuario = repoU.buscarPorEmail(email);
        if (usuario != null && usuario.listaPermisos != null)
            repoU.agregarPermiso(email, permiso);
    }
    
}
