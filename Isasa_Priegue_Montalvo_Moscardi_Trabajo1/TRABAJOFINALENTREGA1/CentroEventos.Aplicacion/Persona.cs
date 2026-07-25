using System;
using System.Security.Cryptography;
using System.Text;

namespace CentroEventos.Aplicacion;

public class Persona
{    public int id { get; }
    public int dni{get; set;}=0;
    public string? nombre{get; set;}
    public string? apellido{get; set;}
    public string? email{get; set;}
    public string? telefono{get; set;}

    public Persona()
    {

    }
    public Persona(int id, int dni, string? nombre, string? apellido, string? email, string? telefono)
    {
        this.id = id;
        this.dni = dni;
        this.nombre = nombre;
        this.apellido = apellido;
        this.email = email;
        this.telefono = telefono;

    }
    public Persona(int dni, string? nombre, string? apellido, string? email, string? telefono)
    {
        this.dni = dni;
        this.nombre = nombre;
        this.apellido = apellido;
        this.email = email;
        this.telefono = telefono;
    }
    public override string ToString()
    {
        return $"ID {id}- DNI {dni}- Nombre {nombre}- Apellido {apellido}- email {email}- telefono {telefono}";
    }
}
