using System;

namespace CentroEventos.Aplicacion;

public class CasoUsoListadoPersonas
{
    private IRepositorioPersona _repo;
    public CasoUsoListadoPersonas(IRepositorioPersona repo)
    {
        _repo = repo;
    }

    public List<Persona> Ejecutar()
    {
        return _repo.GetTodasLasPersonas();
    } 

}
