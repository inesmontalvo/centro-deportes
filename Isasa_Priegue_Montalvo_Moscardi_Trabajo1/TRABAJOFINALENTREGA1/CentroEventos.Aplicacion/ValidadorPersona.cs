using System;
using System.Security.Cryptography;
using System.Text;

namespace CentroEventos.Aplicacion;

public class ValidadorPersona
{
    public bool ValidarCamposCompletos(string? nombre, string? apellido, string? email, int dni, out string mensajeError)
    {
        mensajeError = "";
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || (dni == 0) || string.IsNullOrWhiteSpace(email))
        {
            mensajeError += "Todos los campos son obligatorios";
        }
        return (mensajeError == "");
    }

    public bool ValidarEmailRepetido(string? email, out string mensajeError, IRepositorioPersona repoP)
    {
        mensajeError = "";
        if (repoP.buscarEmail(email))
        {
            mensajeError += "El Email no puede ser uno ya ingresado";
        }
        return (mensajeError == "");
    }

    public bool ValidarEmailRepetidoModificacion(string? email, out string mensajeError, IRepositorioPersona repoP, int id)
    {
        mensajeError = "";
        string? emailviejo = repoP.getEmail(id);
        if (repoP.buscarEmail(email))
        {
            if (email != null && emailviejo != null) // Lo ponemos por los warning de null, emailviejo nunca va a ser null
            {
                if (!email.Equals(emailviejo))
                {

                    mensajeError += "El Email no puede ser uno ya ingresado";
                }
            }
        }
        return (mensajeError == "");
    }


    public bool ValidarDNIRepetido(int dni, out string mensajeError, IRepositorioPersona repoP)
    {
        mensajeError = "";
        if (repoP.buscarDni(dni))
        {
            mensajeError += "El DNI que se ingresa debe ser unico";
        }
        return (mensajeError != "");
    }



}
