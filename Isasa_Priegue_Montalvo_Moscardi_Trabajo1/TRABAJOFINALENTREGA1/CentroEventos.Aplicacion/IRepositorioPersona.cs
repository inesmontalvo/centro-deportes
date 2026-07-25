using System;

namespace CentroEventos.Aplicacion;

public interface IRepositorioPersona
{
    public bool buscarDni(int dni);
    public bool buscarEmail(string? email);

    public bool buscarID(int id);
    public void agregarPersona(Persona p);
    public void Eliminar(int id);
    public void modificarPersona(Persona P, int idPersonavieja);
    public List<Persona> GetTodasLasPersonas();
    public Persona? buscarPersona(int id);
    public string? getEmail(int id);




    

    public Persona? buscarPorEmail(string email);
}
