using System;

namespace CentroEventos.Aplicacion;

public interface IServicioAutorizacion
{
    public bool PoseeElPermiso(string? email, EnumerativoPermiso e);

}
