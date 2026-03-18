using System;
using Viking;
Console.WriteLine("Agrega el nombre de un vikingo");
string? Nombre = Console.ReadLine();

Console.WriteLine("Agrega la casta del vikingo");
string? Casta = Console.ReadLine();

Console.WriteLine("si quieres que tu vikingo sea Granjero elige 1 pero si quieres que sea soldado elige 2");
string opcion = Console.ReadLine();
try
{
    switch (opcion)
    {
        case "1":
            Granjero granjero = new Granjero();
            granjero.Nombre = Nombre;
            Console.WriteLine("El vikingo " + granjero.Nombre + " es un granjero");
            break;
        case "2":
            Soldado soldado = new Soldado();
            soldado.Nombre = Nombre;
            Console.WriteLine("El vikingo " + soldado.Nombre + " es un soldado");
            break;
        default: Console.WriteLine("Opción no válida."); break;

    }

}
catch (Exception ex)
    {
        Console.WriteLine($"Error papu");
    }