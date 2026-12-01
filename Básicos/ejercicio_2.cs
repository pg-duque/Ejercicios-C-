using System;
using System.Collections.Generic;
class Entrenador {
    public string Nombre { get; }
    public int Victorias { get; }
    public int Empates { get; }
    public int Puntos { get { return Victorias * 3 + Empates; } }
    public Entrenador (string nombre, int victorias, int empates) {
        Nombre = nombre; Victorias = victorias; Empates = empates;
    }
}
class Program {
    static void Mostrar(List<Entrenador> lista) {
        if (lista.Count == 0) { Console.WriteLine("Sin entrenadores"); return;}
        lista.Sort((a, b) => {
            int c = b.Puntos.CompareTo(a.Puntos);
            return c != 0 ? c : string.CompareOrdinal(a.Nombre, b.Nombre);
        });
        int posicion = 1;
        int victorias = 0;
        foreach (Entrenador n in lista) {
            Console.WriteLine($"{posicion}. {n.Nombre} - {n.Puntos} pts ({n.Victorias} V, {n.Empates}) A");
            victorias += n.Victorias;
            posicion++;
        }
        Console.WriteLine($"Victorias totales: {victorias}");
    }
    static void Main() {
        var plantilla = new List<Entrenador> {
            new Entrenador("Ash", 4, 1),
            new Entrenador("Misty", 3, 4),
            new Entrenador("Brock", 2, 2),
            new Entrenador("Gary", 5, 0),
            new Entrenador("Serena", 0, 3)
        };
        Mostrar(plantilla);
        Mostrar(new List <Entrenador>());
    }
}