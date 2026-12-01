using System; 
using System.Collections.Generic;
class Mochila {
    private readonly SortedDictionary <string, int> objetos = new SortedDictionary<string, int>(StringComparer.Ordinal);
    private const int Capacidad = 12;
    public int Total() {
        int suma = 0;
        foreach (int cantidad in objetos.Values) suma += cantidad;
        return suma;
    }
    public bool Agregar(string nombre, int cantidad) {
        int libre = Capacidad - Total();
        if (cantidad > libre) {
            Console.WriteLine($"No cabe: {nombre} x{cantidad} (libre {libre})");
            return false;
        }
        int actual;
        objetos.TryGetValue(nombre, out actual);
        objetos[nombre] = actual + cantidad;
        Console.WriteLine($"+ {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }
    public bool Usar(string nombre, int cantidad) {
        int actual;
        if (!objetos.TryGetValue(nombre, out actual) || actual < cantidad) {
            Console.WriteLine($"No tienes: {nombre}");
            return false;
        }
        if (actual == cantidad) objetos.Remove(nombre);
        else objetos[nombre] = actual - cantidad;
        Console.WriteLine($"- {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }
    public void Mostrar() {
        foreach (KeyValuePair<string, int> par in objetos)
            Console.WriteLine($"{par.Key} x{par.Value}");
    }
}

class Program { 
    static void Main() { 
    Mochila m = new Mochila(); 
        m.Agregar("Resina", 4); 
        m.Agregar("Mora", 3); 
        m.Agregar("Comida", 2); 
        m.Agregar("Resina", 2); 
        m.Agregar("Espada", 1); 
        m.Usar("Mora", 3); 
        m.Usar("Pergamino", 1); 
        m.Mostrar(); 
    } 
} 