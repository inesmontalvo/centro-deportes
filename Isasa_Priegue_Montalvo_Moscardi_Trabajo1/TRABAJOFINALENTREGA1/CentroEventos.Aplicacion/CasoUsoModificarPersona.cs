using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoModificarPersona
{
    private IRepositorioEventoDeportivo _repoE;
    private IRepositorioPersona _repoP;
    private IRepositorioReserva _repoR;
    private ValidadorPersona validador;
    private IServicioAutorizacion servicio;
    public CasoUsoModificarPersona(IRepositorioPersona repoP, IRepositorioEventoDeportivo repoE, IRepositorioReserva repoR, ValidadorPersona va, IServicioAutorizacion s)
    {
        _repoE = repoE;
        _repoP = repoP;
        _repoR = repoR;
        validador = va;
        servicio = s;
    }

    public void Ejecutar(Persona P, int idPersonaABorrar, Usuario? U)
    {
        string msjerror;
        if (U != null)
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.UsuarioModificacion))
            {
                throw new ValidacionException("El usuario no posee el permiso");
            }
            if (!_repoP.buscarID(idPersonaABorrar))
            {
                throw new EntidadNotFoundExcepcion("No existe la Persona");
            }
            else if (!validador.ValidarCamposCompletos(P.nombre, P.apellido, P.email, P.dni, out msjerror))
            {
                throw new ValidacionException("todos los campos deben estar completos");
            }
            else if (!validador.ValidarDNIRepetido(P.dni, out msjerror, _repoP))
            {
                throw new DuplicadoException(msjerror);
            }
            else if (!validador.ValidarEmailRepetidoModificacion(P.email, out msjerror, _repoP, idPersonaABorrar))
            {
                throw new DuplicadoException(msjerror);
            }
            else
            {
                _repoP.modificarPersona(P, idPersonaABorrar);
            }
        }
    }
}
