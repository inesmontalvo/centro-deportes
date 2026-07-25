using System;
using System.Formats.Asn1;

namespace CentroEventos.Aplicacion;

public class CasoUsoAltaPersona
{
    private IRepositorioPersona _repoP;
    private ValidadorPersona validador;
    private IServicioAutorizacion servicio;
    public CasoUsoAltaPersona(IRepositorioPersona repoP, ValidadorPersona va, IServicioAutorizacion s)
    {
        _repoP = repoP;
        validador = va;
        servicio = s;

    }
    public void Ejecutar(Persona p,Usuario? U)
    {
        string msjerror;
        if (U != null)
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.UsuarioAlta))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            if (!validador.ValidarCamposCompletos(p.nombre, p.apellido, p.email, p.dni, out msjerror))
            {
                throw new ValidacionException(msjerror);
            }
            else if (!validador.ValidarDNIRepetido(p.dni, out msjerror, _repoP))
            {
                throw new DuplicadoException(msjerror);
            }
            else if (!validador.ValidarEmailRepetido(p.email, out msjerror, _repoP))
            {
                throw new DuplicadoException(msjerror);
            }
            else
            {
                _repoP.agregarPersona(p);
            }
        }
    }

}
