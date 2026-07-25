using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoModificacionEventoDeportivo
{
    private IRepositorioPersona _repoP;
    private IRepositorioEventoDeportivo _repoE;
    private ValidadorEventoDeportivo v;
    private IServicioAutorizacion servicio;
    public CasoUsoModificacionEventoDeportivo(IRepositorioEventoDeportivo repoE, IRepositorioPersona persona, ValidadorEventoDeportivo va, IServicioAutorizacion s)
    {
        _repoE = repoE;
        _repoP = persona;
        v = va;
        servicio = s;
    }
    public void Ejecutar(EventoDeportivo evento, int id, Usuario? U)
    {
        string msj = "";
        if (U != null)
        {
            if (!servicio.PoseeElPermiso(U.email, EnumerativoPermiso.EventoModificacion))
            {
                throw new ValidacionException("El usuario no posee el permiso");
            }
            if (!v.ValidarDuracion(evento.DuracionHoras, out msj))
            {
                throw new ValidacionException("la duracion ");
            }
            else if (!v.ValidarCupos(evento.cupomaximo, out msj))
            {
                throw new ValidacionException("Tiene que haber los suficientes cupos");
            }
            else if (!v.ValidarNombreyDescripcion(evento.nombre, evento.descripcion, out msj, _repoP))
            {
                throw new ValidacionException("Nombre y descripcion deben estar completos");
            }
            else if (!v.ValidarResponsable(evento.responsableID, out msj, _repoP))
            {
                throw new ValidacionException("El responsable debe existir");
            }
            else if (!_repoE.buscarID(evento.id))
            {
                throw new EntidadNotFoundExcepcion("No existe el Evento");
            }
            else if (!v.fechaPosterior(evento.FechaHoraInicio))
            {
                throw new ValidacionException("La fecha de inicio debe ser poosterior a la actual");
            }
            else
            {
                _repoE.modificarEventoDeportivo(evento, id);
            }
        }
    }
}
