using System;

namespace CentroEventos.Aplicacion;

public class FalloAutorizacionException: Exception
{
    public FalloAutorizacionException(String msj):base(msj){

    }
    
}


//if (!Validador....Validar(persona, out msj)){
    //throw new ValidadorException(msj);
//}