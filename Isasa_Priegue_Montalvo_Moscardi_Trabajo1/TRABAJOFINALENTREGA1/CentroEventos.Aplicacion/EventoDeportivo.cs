using System;

namespace CentroEventos.Aplicacion;

public class EventoDeportivo
{
    public int id{get;}
    public string? nombre{get; set;}
    public string? descripcion{get; set;}
    public DateTime FechaHoraInicio{get; set;}
    public double DuracionHoras{get; set;}
    public int cupomaximo{get; set;}
    public int responsableID{get; set;}

    public EventoDeportivo()
    {
        
    }
    public EventoDeportivo(string? nombreP, string? descripcionP,
                            DateTime F, double D, int Cmax, int Res)
    {
        nombre = nombreP;
        descripcion = descripcionP;
        FechaHoraInicio = F;
        DuracionHoras = D;
        cupomaximo = Cmax;
        responsableID = Res;
    }
    public EventoDeportivo(int idP,string? nombreP, string? descripcionP,
                            DateTime F, double D, int Cmax, int Res)
    {
        id = idP;
        nombre = nombreP;
        descripcion = descripcionP;
        FechaHoraInicio = F;
        DuracionHoras = D;
        cupomaximo = Cmax;
        responsableID = Res;
                            }
    public override string ToString()
    {
        return $"ID {id}- Nombre {nombre}-Descripcion{descripcion}- Fecha y hora de inicio{FechaHoraInicio}-Duracion {DuracionHoras}- Cupos maximos{cupomaximo}-ID de responsalbe {responsableID}";
    }


}
