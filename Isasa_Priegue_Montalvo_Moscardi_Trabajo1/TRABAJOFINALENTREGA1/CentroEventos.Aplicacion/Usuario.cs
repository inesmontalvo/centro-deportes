using System;
using System.Text;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;
namespace CentroEventos.Aplicacion;

public class Usuario
{
    public string? nombre { get; set; }
    public string? apellido { get; set; }
    public string? email { get; set; }
    public string? contraseña { get; set; }
    public List<EnumerativoPermiso>? listaPermisos { get; set; } = new List<EnumerativoPermiso>();

    public Usuario()
    {
        
    }
    public Usuario(string nombre, string apellido, string email, string contraseña)
    {
        this.apellido = apellido;
        this.email = email;
        this.nombre = nombre;
        string aux;
        using var sha = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
        byte[] hash = sha.ComputeHash(bytes);
        aux = Convert.ToHexString(hash);
        this.contraseña = aux;

        }
    
}
