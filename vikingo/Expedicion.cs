using System;
using System.Collections.Generic;


namespace Viking
{
    public class Expedicion
    {
        public List<Vikingo> vikingos = new List<Vikingo>();
        public List<ObjetivoVikingo> vikingos_objetivo = new List<ObjetivoVikingo>();

        public virtual void SubirVikingo(Vikingo v)
        {
            if (!v.EsProductivo())
            {
                Console.WriteLine("El vikingo no es productivo");
            }

            if (v.casta is Jarl && v is Soldado s && s.Armas > 0)
            {
                Console.WriteLine("Un Jarl no puede tener armas");
            }
            else if (v.casta is Thrall && v is Soldado s2 && s2.Armas == 0)
            {
                Console.WriteLine("Un Thrall debe tener armas");
            }
            else if (v.casta is Karl && v is Soldado s3 && s3.Armas == 0)
            {
                Console.WriteLine("Un Thrall debe tener armas");
            }
            else
            {
                Console.WriteLine("Vikingo subido a la expedición");
            }

            vikingos.Add(v);
        }

        public override bool Valelapena(Expedicion e)
        {
            if()
        }
    }

    public abstract class ObjetivoVikingo
    {
        public abstract int Botin(int cantidadVikingos);
    }
}