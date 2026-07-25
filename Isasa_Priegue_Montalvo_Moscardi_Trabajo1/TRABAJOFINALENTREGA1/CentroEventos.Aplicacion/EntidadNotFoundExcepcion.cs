using System;

namespace CentroEventos.Aplicacion;

public class EntidadNotFoundExcepcion: Exception{
    public EntidadNotFoundExcepcion(string msj):base(msj){

    }
}
