using System;

namespace CentroEventos.Repositorios;

public class ArchivoIDs
{
    readonly string _nombreA = @"C:\Users\Juanma\Desktop\Isasa_Priegue_Montalvo_Moscardi_Trabajo1\TRABAJOFINALENTREGA1\CentroEventos.Consola\ArchivoDeIds.txt";

    private List<int> getIds()
{
    List<int> result = new List<int>();

    using (StreamReader sr = new StreamReader(_nombreA))
    {
        for (int i = 0; i < 3; i++)
        {
            string? aux = sr.ReadLine();
            int id = (aux != null) ? int.Parse(aux) : 0;
            result.Add(id);
        }
    }

    return result;
    }
        public int getIdEventoDeportivo()
    {
        List<int> lista = getIds(); 
        int id = lista.ElementAt(0); 
        id++; 
        lista[0] = id;

    
        using (StreamWriter sw = new StreamWriter(_nombreA, false))
        {
            foreach (int valor in lista)
            {
                sw.WriteLine(valor);
            }
        }

        return id;
    }
    

    public int getIdPersona()
{
    List<int> lista = getIds(); 
    int id = lista.ElementAt(1);
    id++; 
    lista[1] = id; 

   
    using (StreamWriter sw = new StreamWriter(_nombreA, false)) 
    {
        foreach (int aux in lista)
        {
            sw.WriteLine(aux);
        }
    }

    return id;
}
    
    public int getIdReservas()
{
    List<int> lista = getIds();
    int id = lista.ElementAt(2);
    id++;
    lista[2] = id;

    using (StreamWriter sw = new StreamWriter(_nombreA, false))
    {
        foreach (int aux in lista)
        {
            sw.WriteLine(aux);
        }
    }

    return id;
}

}
