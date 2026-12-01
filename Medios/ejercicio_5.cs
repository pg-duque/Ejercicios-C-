using System;
using System.Collections.Generic; 
class Program
{
    static readonly string[] cueva =
    {
        "...R..", 
        ".R....",
        "....R.", 
        ".R....", 
        ".....M"   
    };
    static IEnumerable<(int x, int y)> Ruta(int x, int y, string ordenes)
    {
        foreach (char o in ordenes)
        {
            switch (o)
            {
                case 'N': y--; break; 
                case 'S': y++; break; 
                case 'E': x++; break; 
                case 'O': x--; break; 
            }
            yield return (x, y);
        }
    }
    static void Simular(string nombre, string ordenes)
    {
        Console.WriteLine($"Ruta {nombre} ({ordenes}):");
        int pasos = 0;
        foreach ((int x, int y) in Ruta(0, 3, ordenes))
        {
            pasos++;
            if (y < 0 || y >= cueva.Length || x < 0 || x >= cueva[y].Length)
            {
                Console.WriteLine($" paso {pasos}: ({x}, {y}) fuera del campo");
                break;
            }
            char celda = cueva[y][x];
            if (celda == 'R') { 
                Console.WriteLine($"  paso {pasos}: ({x},{y}) choca con roca"); 
                break; 
            }
            if (celda == 'M') { 
                Console.WriteLine($"  paso {pasos}: ({x},{y}) GMETA alcanzada"); 
                break; 
            } 
            Console.WriteLine($"  paso {pasos}: ({x},{y})");
        }
        if (pasos == 0) Console.WriteLine("  sin movimiento"); 
        Console.WriteLine($"  pasos recorridos: {pasos}");
    }
    static void Main()
    {
        Simular("A", "NEEEE"); 
        Simular("B", "SEEEEE"); 
        Simular("C", "NNNNN"); 
        Simular("D", ""); 
    }
}