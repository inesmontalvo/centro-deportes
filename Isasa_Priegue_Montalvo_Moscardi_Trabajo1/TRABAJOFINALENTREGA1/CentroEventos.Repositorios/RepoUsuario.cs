using System;
using System.Runtime.InteropServices;
using CentroEventos.Aplicacion;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Cryptography;

namespace CentroEventos.Repositorios;

public class RepoUsuario : IRepositorioUsuario
{


    public void EliminarUsuario(string? email)
    {
        using var context = new CentroEventosContext();
        var Usuario = context.Usuarios.FirstOrDefault(U => U.email != null && U.email.Equals(email));
        if (Usuario != null)
        {
            context.Usuarios.Remove(Usuario);
            context.SaveChanges();
        }
    }

    public void EliminarPermiso(string? email, EnumerativoPermiso e)
    {
        using var context = new CentroEventosContext();
        var Usuario = context.Usuarios.FirstOrDefault(U => U.email != null && U.email.Equals(email));
        if ((Usuario != null) && (Usuario.listaPermisos != null))
        {
            Usuario.listaPermisos.Remove(e);
            context.SaveChanges();
        }

    }
    public List<EnumerativoPermiso>? getEnumerativos(string email)
    {
        using var context = new CentroEventosContext();
        var Usuario = context.Usuarios.FirstOrDefault(p => string.Equals(p.email, email));
        if (Usuario == null)
        {
            return null;
        }
        else
        {
            return Usuario.listaPermisos;
        }
    }
    public Usuario? buscarPorEmail(string? email)
    {
        using var context = new CentroEventosContext();
        return context.Usuarios.FirstOrDefault(p => string.Equals(p.email, email));

    }
    public void agregarUsuario(Usuario U2)
    {
        using var context = new CentroEventosContext();
        var cant = context.Usuarios.Count();
        if (cant == 0)
        {
            U2.listaPermisos?.Add(EnumerativoPermiso.EventoAlta);
            U2.listaPermisos?.Add(EnumerativoPermiso.EventoBaja);
            U2.listaPermisos?.Add(EnumerativoPermiso.EventoModificacion);
            U2.listaPermisos?.Add(EnumerativoPermiso.ReservaAlta);
            U2.listaPermisos?.Add(EnumerativoPermiso.ReservaBaja);
            U2.listaPermisos?.Add(EnumerativoPermiso.ReservaModificacion);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioAlta);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioBaja);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioModificacion);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioEliminar);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioModificar);
            U2.listaPermisos?.Add(EnumerativoPermiso.UsuarioListar);
        }
        context.Usuarios.Add(U2);
        context.SaveChanges();
    }

    public void agregarPermiso(string? email, EnumerativoPermiso permiso)
    {
        using var context = new CentroEventosContext();
        var us = context.Usuarios.FirstOrDefault(u => u.email != null && u.email.Equals(email));
        if (us != null)
        {
            if (us.listaPermisos != null)
                us.listaPermisos.Add(permiso);
            context.SaveChanges();
        }
    }
    public void modificarUsuario(string? email, Usuario? usuario)
    {
        using var context = new CentroEventosContext();
        var us = context.Usuarios.FirstOrDefault(u => u.email != null && u.email.Equals(email));
        if (us != null && usuario != null)
        {
            us.apellido = usuario.apellido;
            us.nombre = usuario.nombre;
            string aux;
            if (usuario.contraseña != null)
            {
                using var sha = SHA256.Create();
                byte[] bytes = Encoding.UTF8.GetBytes(usuario.contraseña);
                byte[] hash = sha.ComputeHash(bytes);
                aux = Convert.ToHexString(hash);
                us.contraseña = aux;
                context.SaveChanges();
            }
        }
    }
    public List<Usuario> listarUsuarios()
    {
        using var context = new CentroEventosContext();
        return context.Usuarios.ToList();

    }
}
