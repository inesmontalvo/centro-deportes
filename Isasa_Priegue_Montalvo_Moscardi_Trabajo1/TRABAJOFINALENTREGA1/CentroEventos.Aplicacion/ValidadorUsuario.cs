using System;
using System.Text;
using System.Security.Cryptography;
using System.Net.Cache;

namespace CentroEventos.Aplicacion;

public class ValidadorUsuario
{

    public bool validarContraseña(string? contraseña, Usuario U, IRepositorioUsuario repoP)
    {
        Usuario aux = repoP.buscarPorEmail(U.email) ?? new Usuario(); //Sabemos que nunca va a dar null la busqueda de la persona(Chequeamos la existencia con el email)
        string contrahash;
        if (contraseña != null)
        {

            using var sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
            byte[] hash = sha.ComputeHash(bytes);
            contrahash = Convert.ToHexString(hash);
            return contrahash == aux.contraseña;
        }
        else return false;
    }
    public bool validarEmail(string? email, IRepositorioUsuario repo)
    {
        return repo.buscarPorEmail(email) == null;
    }
}


