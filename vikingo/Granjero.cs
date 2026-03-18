namespace Viking
{
    public class Granjero : Vikingo
    {
        public float Hectareas;
        public int CantHijos;
        public override bool EsProductivo()
    {
        return Hectareas >= CantHijos * 2;
    }
    }
}