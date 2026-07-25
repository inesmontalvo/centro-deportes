using System;

namespace CentroEventos.Aplicacion;

public class ValidadorEventoDeportivo{



    public bool ValidarNombreyDescripcion(string? nombre, string? descripcion, out string mensajeError, IRepositorioPersona persona)
    {
        mensajeError = "";
        if (string.IsNullOrWhiteSpace(nombre) || (string.IsNullOrWhiteSpace(descripcion)))
        {
            mensajeError += "Nombre y descripcion no deben estar vacios";
        }
        return (mensajeError == "");

    }
        public bool fechaPosterior(DateTime hora)
    {
        if (hora <= DateTime.Today.AddDays(1))
        {
            return false;
        }
        else return true;
}

    public bool ValidarFechaHoraInicio(DateTime hora, out string mensajeError)
    {
        mensajeError = "";
        if (hora < DateTime.Today.AddDays(1))
        {
            mensajeError += "La hora debe ser igual posterior a la actual";
        }
        return (mensajeError == "");
    }

    public bool ValidarCupos(int cupomax, out string mensajeError){
        mensajeError="";
         if(cupomax<=0){
            mensajeError+="La cantidad de cupos maximos debe ser mayor a 0";
        }
        return mensajeError=="";
    }

    public bool ValidarDuracion(double duracion,out string mensajeError){
        mensajeError="";
        if(duracion<=0){
            mensajeError+="La cantidad de horas debe ser mayor a 0";
        }
        return (mensajeError=="");
    }

    public bool ValidarResponsable(int id, out string mensajeError, IRepositorioPersona RepoP){
        mensajeError="";
        if (!RepoP.buscarID(id))
        {
            mensajeError += "El ID del responsable debe conicidir con una persona existente";
        }
        return mensajeError =="";
    }
} 

