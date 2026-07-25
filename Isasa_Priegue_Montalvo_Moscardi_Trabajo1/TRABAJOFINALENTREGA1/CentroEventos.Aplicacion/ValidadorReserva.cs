using System;

namespace CentroEventos.Aplicacion;

public class ValidadorReserva
{
    public bool ValidarLugarDisponible(int EventoDeportivoID, out string msjerror,
    IRepositorioReserva repoR, IRepositorioEventoDeportivo repoE)
    {
        msjerror = "";
        if (repoR.contarReservas(EventoDeportivoID) >= repoE.preguntarCupoMaximo(EventoDeportivoID))
        {
            msjerror += "No hay lugar para este evento";
        }

        return (msjerror == "");
    }

    public bool ValidarIDPersona(int IDPersona, IRepositorioPersona repoP, out string msjerror)
    {
        msjerror = "";
        if (!(repoP.buscarID(IDPersona)))
        {
            msjerror += "El ID de la persona que quiere hacer la reserva no existe";
        }
        return (msjerror == "");

    }

    public bool ValidarIDEventoDeportivo(int IDEvento, IRepositorioEventoDeportivo repoE, out string msjerror)
    {
        msjerror = "";
        if (!(repoE.buscarID(IDEvento)))
        {
            msjerror += "El ID del evento deportivo no existe";
        }
        return (msjerror == "");
    }

    public bool ReservaNoDuplicada(int Personaid, int EventoID, IRepositorioReserva repoR, out string msjerror)
    {
        msjerror = "";
        if (repoR.YaReservo(Personaid, EventoID))
        {
            msjerror += "Esta persona ya reservo este evento";
        }
        return (msjerror == "");
    }

    public bool existeIDReserva(int id, IRepositorioReserva repo, out string msj)
    {
        msj = "";
        if (!repo.existeReserva(id))
        {
            msj = "No existe la reserva";
        }
        return (msj == "");
    }
    

}
