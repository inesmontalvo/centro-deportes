using System;
using System.Reflection.Metadata.Ecma335;
using System.Xml.XPath;

namespace CentroEventos.Aplicacion;

public class CasoUsoListarAsistencias
{
    private IRepositorioReserva _repoR;
    private IRepositorioPersona _repoP;
    private IRepositorioEventoDeportivo _repoE;
    public CasoUsoListarAsistencias(IRepositorioEventoDeportivo repoE, IRepositorioPersona repoP, IRepositorioReserva repoR)
    {
        _repoE = repoE;
        _repoP = repoP;
        _repoR = repoR;
    }
    public List<Persona> Ejecutar(int id)
    {
        List<Persona> result = new List<Persona>();
        if (!_repoE.buscarID(id))
        {
            throw new EntidadNotFoundExcepcion("No existe el evento");
        }

        EventoDeportivo? aux = _repoE.buscarYRetornarEvento(id);

        if (aux == null)
        {
            throw new EntidadNotFoundExcepcion("No se encontró el evento después de la búsqueda");
        }

        if (aux.FechaHoraInicio >= DateTime.Now)
        {
            throw new ValidacionException("El evento no ha sucedido");
        }
        List<int> listaId = _repoR.PersonasConReservasEnEventoPresentes(id);
        foreach (int idaux in listaId)
        {
            var persona = _repoP.buscarPersona(idaux);
            if (persona != null)
            {
                result.Add(persona);
            }
        }
        return result;
    }

}

