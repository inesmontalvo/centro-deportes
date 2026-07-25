using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoAltaEvento
{

    private IRepositorioEventoDeportivo _repoE;
    private IRepositorioPersona _repoP;
    private IServicioAutorizacion servicio;
    private ValidadorEventoDeportivo vaE;
    public CasoUsoAltaEvento(IRepositorioEventoDeportivo repoE, IRepositorioPersona repoP, IServicioAutorizacion s, ValidadorEventoDeportivo v)
    {
        _repoE = repoE;
        _repoP = repoP;
        servicio = s;
        vaE = v;
    }
    public void Ejecutar(EventoDeportivo evento, Usuario? U)
    {
        string msj;
        if (U != null)//Sabemos que U siempre va a ser distinto de null
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.EventoAlta))
            {
                throw new FalloAutorizacionException("El usuario no posee el permiso");
            }
            else if (!vaE.ValidarNombreyDescripcion(evento.nombre, evento.descripcion, out msj, _repoP))
            {
                throw new ValidacionException(msj);
            }
            else if (!vaE.ValidarFechaHoraInicio(evento.FechaHoraInicio, out msj))
            {
                throw new ValidacionException(msj);
            }
            else if (!vaE.ValidarCupos(evento.cupomaximo, out msj))
            {
                throw new ValidacionException(msj);
            }
            else if (!vaE.ValidarDuracion(evento.DuracionHoras, out msj))
            {
                throw new ValidacionException(msj);
            }
            else if (!vaE.ValidarResponsable(evento.responsableID, out msj, _repoP))
            {
                throw new EntidadNotFoundExcepcion(msj);//al repo
            }
            else _repoE.agregarEvento(evento);
        }
    }
}

