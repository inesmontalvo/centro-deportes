using System;

namespace CentroEventos.Aplicacion;

public class DuplicadoException: Exception
{
    public DuplicadoException(string msj): base(msj){
        
    }

}
