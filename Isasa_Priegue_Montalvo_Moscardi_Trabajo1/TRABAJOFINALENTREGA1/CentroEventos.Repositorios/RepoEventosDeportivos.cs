using System;
using System.Net.Mime;
using CentroEventos.Aplicacion;
using Microsoft.EntityFrameworkCore;

namespace CentroEventos.Repositorios;

public class RepoEventosDeportivos : IRepositorioEventoDeportivo
{
    
    public List<EventoDeportivo> getTodosLosEventos()
    {
        using var context = new CentroEventosContext();
        return context.EventoDeportivo.ToList();
    }



    public bool buscarID(int id)
    {
        using var context = new CentroEventosContext();
        return (context.EventoDeportivo.FirstOrDefault(i => i.id == id)) != null;

    }


    public int preguntarCupoMaximo(int id)  // 
    {
        using var context = new CentroEventosContext();
        var evento = context.EventoDeportivo.FirstOrDefault(e => e.id == id);


        return evento?.cupomaximo ?? 0;

    }


    public bool EsResponsable(int idPersona)
    {
        using var context = new CentroEventosContext();
        var evento = context.EventoDeportivo.FirstOrDefault(e => e.responsableID == idPersona);
        if (evento != null)
        {
            return true;
        }
        else return false;
    }

    public void agregarEvento(EventoDeportivo e)
    {
        using var context = new CentroEventosContext();
        var evento = context.EventoDeportivo.Add(e);
        context.SaveChanges();
    }

    public List<EventoDeportivo> buscarEventosFuturos()
    {
        using var context = new CentroEventosContext();
        return context.EventoDeportivo.Where(e => e.FechaHoraInicio >= DateTime.Now).ToList();
    }

    public void darDeBaja(int id)
    {
        using var context = new CentroEventosContext();
        var evento = context.EventoDeportivo.FirstOrDefault(e => e.id == id);
        if (evento != null)
        {
            context.EventoDeportivo.Remove(evento);
            context.SaveChanges();
        }
    }

    public void modificarEventoDeportivo(EventoDeportivo e, int id)
    {
        using var context = new CentroEventosContext();
        var evento = context.EventoDeportivo.FirstOrDefault(ev => ev.id == id);
        if (evento != null)
        {
            evento.cupomaximo = e.cupomaximo;
            evento.descripcion = e.descripcion;
            evento.DuracionHoras = e.DuracionHoras;
            evento.FechaHoraInicio = e.FechaHoraInicio;
            evento.nombre = e.nombre;
            evento.responsableID = e.responsableID;
            context.SaveChanges();
        }

    }
    public EventoDeportivo? buscarYRetornarEvento(int id)
    {
        using var context = new CentroEventosContext();
        return context.EventoDeportivo.FirstOrDefault(e => e.id == id);

    }

}
