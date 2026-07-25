using System;

namespace CentroEventos.Aplicacion;

public class ValidacionException: Exception
{
    public ValidacionException(string msj): base(msj){
    }
}