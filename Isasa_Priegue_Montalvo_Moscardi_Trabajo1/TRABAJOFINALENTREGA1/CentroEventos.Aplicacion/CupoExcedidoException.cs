using System;

namespace CentroEventos.Aplicacion;

public class CupoExcedidoException: Exception 
{
    public CupoExcedidoException(string msj): base(msj){
        
    }

}
