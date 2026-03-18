namespace Viking
{
    public class Soldado : Vikingo
    {
        public int Armas;
        public int Asesinatos;
        public override bool EsProductivo()
        {
            if (Asesinatos > 20)

                return true;

            else
                return false;
        }
        
        public int SubirSoldado(Vikingo vikingo)
        {
            if (!vikingo.EsProductivo())
            {
                Console.WriteLine("El vikingo no es productivo");

            }
            else
                Armas += 1;
                return Armas;

        }
    }
}