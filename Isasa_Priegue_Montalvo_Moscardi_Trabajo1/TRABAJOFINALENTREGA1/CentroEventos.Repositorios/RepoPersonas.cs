using System;
using System.Runtime.InteropServices;
using CentroEventos.Aplicacion;


namespace CentroEventos.Repositorios;

public class RepoPersonas : IRepositorioPersona
{


    public Persona? buscarPorEmail(string email)
    {
        using var context = new CentroEventosContext();
        var P = context.Personas.FirstOrDefault(pe => pe.email == email);
        return P;
}


    public string? getEmail(int id)
    {
        using var context = new CentroEventosContext();
        var per = context.Personas.FirstOrDefault(p => p.id == id);
        if (per != null)
        {
            return per.email;
        }
        return null;
}
    public List<Persona> GetTodasLasPersonas()
    {
        using var context = new CentroEventosContext();
        return context.Personas.ToList();
    }
    public bool buscarDni(int dni)
    {
        using var context = new CentroEventosContext();
        return (context.Personas.Where(i => i.dni == dni)) != null;
    }
    public bool buscarEmail(string? email)
    {
        using var context = new CentroEventosContext();
        return context.Personas.FirstOrDefault(p => p.email == email) != null;
    }
    public bool buscarID(int id)
    {
        using var context = new CentroEventosContext();
        return context.Personas.FirstOrDefault(p => p.id == id) != null;
    }
    public void agregarPersona(Persona p)
    {
        using var context = new CentroEventosContext();
        context.Personas.Add(p);
        context.SaveChanges();
    }
    public void Eliminar(int id)
    {
        using var context = new CentroEventosContext();
        var persona = context.Personas.FirstOrDefault(p => p.id == id);
        if (persona != null)
        {
            context.Personas.Remove(persona);
            context.SaveChanges();
        }
    }
    public void modificarPersona(Persona p, int id)
    {
        using var context = new CentroEventosContext();
        var persona = context.Personas.FirstOrDefault(pe => pe.id == id);
        if (persona != null)
        {
            persona.apellido = p.apellido;
            persona.dni = p.dni;
            persona.email = p.email;
            persona.nombre = p.nombre;
            context.SaveChanges();
        }
    }
    public Persona? buscarPersona(int id)
    {
        using var context = new CentroEventosContext();
        return context.Personas.FirstOrDefault(pe => pe.id == id);
    }


    
}

