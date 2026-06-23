/*
Crea un sistema de biblioteca digital, el mismo consiste de elementos digitales
y posibilidad de retiro físico. El sistema debe consistir de:
• Clase abstracta Material con atributos comunes: título, autor, año
• Clases hijas: Libro, Revista, AudioLibro, DVD
• Interfaz: IPrestable con métodos: prestar(), devolver(), estaDisponible()
• Manejar excepciones para: material no disponible, límite de préstamos 
*/
using _2___Biblioteca_Digital;

Console.WriteLine("");

AudioLibro audio = new AudioLibro();
DVD dvd = new DVD();
Libro libro = new Libro();
Revista revista = new Revista();

int opcion = 0;

while (opcion != 17) //devolver - disponible - prestar
{
    try 
    {

        Console.WriteLine("1 - Agregar libro");
        Console.WriteLine("2 - Prestar libro");
        Console.WriteLine("3 - Devolver libro");
        Console.WriteLine("4 - Ver disponible");

        Console.WriteLine("5 - agregar revista");
        Console.WriteLine("6");
        Console.WriteLine("7");
        Console.WriteLine("8");

        Console.WriteLine("9 - Agregar DVD");
        Console.WriteLine("10");
        Console.WriteLine("11");
        Console.WriteLine("12");

        Console.WriteLine("13 - Agregar Audio Libro");
        Console.WriteLine("14");
        Console.WriteLine("15");
        Console.WriteLine("16");

        Console.WriteLine("17 - cierra programa");

        Console.WriteLine("Ingrese opcion");
        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                break;

        }

    }
    catch { }
}


