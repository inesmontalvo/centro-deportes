using System;

namespace CentroEventos.Aplicacion;

public class OperacionInvalidaException: Exception
{
    public OperacionInvalidaException(string msj): base(msj){

    }

}
