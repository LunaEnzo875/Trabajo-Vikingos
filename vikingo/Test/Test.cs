using Viking;
namespace Test
{
    public class TestExpedicion
    {
        [Fact]
        public void CuandoSeUnaUnVikingoaLaExpedicionDebedarOk()
        {
        // var Expedicion = new List <Expedicion>
        // {
        //     new Expedicion()
        // } 

            Expedicion expedicion = new Expedicion(

                new List<vikingo>(
                    new Vikingo(1,new Thrall("Thrall"),"ezequiel"),
                    new Vikingo(2,new Jarl("Jarl"),"Maycol")
                )

            );

            var Si = new Vikingo (3,new Karl("Karl"),"Sofia");
            expedicion.SubirVikingo(Si);    
            Assert.True(expedicion.SubirVikingo(Si));

        }
    }
}