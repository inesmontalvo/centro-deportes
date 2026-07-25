using System;
using CentroEventos.Aplicacion;

namespace CentroEventos.Repositorios;

public class RepoReservas : IRepositorioReserva
{

    public List<Reserva> GetTodasLasReservas()
    {
        using var context = new CentroEventosContext();
        return context.Reservas.ToList();
    }

    public bool tieneReservas(int id)
    {
         using var context = new CentroEventosContext();
        var reserva= context.Reservas.FirstOrDefault(r => r.id == id);
        if (reserva != null)
        {
            return true;
        }
        else return false;
    }

    public bool tieneCupos(int id, int cantMaxCupos)
    {
         using var context = new CentroEventosContext();
        var lista = context.Reservas.Where(re => re.id == id).ToList();
        return lista.Count < cantMaxCupos;
    }

    public void agregarReserva(Reserva r)
    {

        using var context = new CentroEventosContext();
        context.Reservas.Add(r);
            context.SaveChanges();
        
    }


    public bool existeReserva(int id)
    {
        using var context = new CentroEventosContext();
        var reserva = context.Reservas.FirstOrDefault(i => i.id == id);
        if (reserva != null)
            return true;
        else
            return false;
    }

    public bool existeReservasEnEvento(int id)
    {
        using var context = new CentroEventosContext();
        var reserva = context.Reservas.FirstOrDefault(i => i.EventoDeportivoID == id);
        if (reserva != null)
            return true;
        else
            return false;
    }

    public bool YaReservo(int id, int idEvento)
    {
        using var context = new CentroEventosContext();
        var reserva = context.Reservas.FirstOrDefault(i => i.PersonaID == id && i.EventoDeportivoID== idEvento);
        if (reserva != null)
            return true;
        else
            return false;
    }

    public void darDeBaja(int idReserva)
    {
        using var context = new CentroEventosContext();
        var reserva = context.Reservas.FirstOrDefault(re => re.id == idReserva);
        if (reserva != null) {
            context.Reservas.Remove(reserva);
            context.SaveChanges();
        }        
    }

    public void modificar(Reserva r, EstadoEnum estado)
    {
        using var context = new CentroEventosContext();
        var reserva = context.Reservas.FirstOrDefault(re => re.id == r.id);
        if (reserva != null)
        {
            reserva.EstadoAsistencia = estado;
            context.SaveChanges();
        }
    }
    public int contarReservas(int IDEvento)
    {
         using var context = new CentroEventosContext();
        var reserva = context.Reservas.Where(re => re.EventoDeportivoID == IDEvento).ToList();
        return reserva.Count;
    }

    public List<int> PersonasConReservasEnEventoPresentes(int idEvento)
    {
        using var context = new CentroEventosContext();
        var lista= context.Reservas.Where(re => re.EventoDeportivoID == idEvento && re.EstadoAsistencia == EstadoEnum.Presente).ToList();
        List<int> reservas = new List<int>(); 
        foreach (Reserva aux in lista)
        {
            reservas.Add(aux.PersonaID);
        }
        return reservas;
    } 
}
