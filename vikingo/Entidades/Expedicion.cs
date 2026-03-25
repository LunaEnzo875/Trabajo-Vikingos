using System;
using System.Collections.Generic;


namespace Viking
{
    public class Expedicion : aldea
    {
        public List<Vikingo> vikingos = new List<Vikingo>();

    public Expedicion (List<vikingo> vikingos,List<ObjetivoVikingo> vikingos_objeto)
    {
        vikingos=vikingos;
        vikingos_objetivo = vikingos_objetivo;
    }


        public virtual bool SubirVikingo(Vikingo v)
        {
            if (!v.EsProductivo())
            {
                Console.WriteLine("El vikingo no es productivo");
                return false;
            }

            if (v.casta is Jarl && v is Soldado s && s.Armas > 0)
            {
                Console.WriteLine("Un Jarl no puede tener armas");
                return false;
            }
            else if (v.casta is Thrall && v is Soldado s2 && s2.Armas == 0)
            {
                Console.WriteLine("Un Thrall debe tener armas");
                return false;
            }
            else if (v.casta is Karl && v is Soldado s3 && s3.Armas == 0)
            {
                Console.WriteLine("Un Thrall debe tener armas");
                return false;
            }
            else
            {
                Console.WriteLine("Vikingo subido a la expedición");
            }
            vikingos.Add(v);
            return true;
        }


        public bool ValioLaPena()
        {
            if()
            return true;
        }
    }


}