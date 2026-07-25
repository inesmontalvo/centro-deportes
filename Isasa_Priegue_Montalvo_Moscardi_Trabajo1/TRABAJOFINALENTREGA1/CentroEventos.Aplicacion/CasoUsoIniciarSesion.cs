using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoIniciarSesion
{
private readonly IRepositorioUsuario _repo;
    public CasoUsoIniciarSesion(IRepositorioUsuario repo)
    {
        _repo = repo;
    }
    public Usuario Ejecutar(string? email, string? contraseña, ValidadorUsuario validador)
    {
        var usuario = _repo.buscarPorEmail(email)
            ?? throw new EntidadNotFoundExcepcion("Usuario no encontrado");

        validador.validarContraseña(contraseña,usuario,_repo);
        return usuario;
    }
}
