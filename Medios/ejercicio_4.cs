using System;
using System.Collections.Generic;
interface IItem { string Nombre { get; } int Peso { get; } }
class Herramienta : IItem
{
    public string Nombre { get; }
    public int Peso { get; }
    public Herramienta(string nombre, int peso) { Nombre = nombre; Peso = peso; }
}
class Potion : IItem
{
    public string Nombre { get; }
    public int Peso { get; }
    public Potion(string nombre, int peso) { Nombre = nombre; Peso = peso; }
}

class CofreLlenoException : Exception
{
    public CofreLlenoException(string mensaje) : base(mensaje) { }
}
class Cofre<T> where T : class, IItem
{
    private readonly List<T> items = new List<T>();
    private readonly int pesoMax;
    public Cofre(int pesoMax) { this.pesoMax = pesoMax; }
    public int PesoMax { get { return pesoMax; } }
    public int PesoTotal
    {
        get { int suma = 0; foreach (T i in items) suma += i.Peso; return suma; }
    }
    public void Agregar(T item)
    {
        if (item == null) throw new ArgumentNullException("item");
        int libre = pesoMax - PesoTotal;
        if (item.Peso > libre) throw new CofreLlenoException($"{item.Nombre} pesa {item.Peso} y solo quedan {libre}");
        items.Add(item);
    }
    public T Obtener(string nombre)
    {
        foreach (T i in items) if (i.Nombre == nombre) return i;
        throw new KeyNotFoundException("No existe: " + nombre);
    }
}
class Program
{
    static void Intentar(string etiqueta, Action accion)
    {
        try
        {
            accion();
            Console.WriteLine($"{etiqueta}: ok");
        }
        catch (CofreLlenoException e)
        {
            Console.WriteLine($"{etiqueta}: LLENO - {e.Message}");
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine($"{etiqueta}: NO ENCONTRADO - {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"{etiqueta}: ERROR {e.GetType().Name}");
        }
        finally
        {
            Console.WriteLine($"  [fin de {etiqueta}]");
        }
    }
    static void Main()
    {
        var herramientas = new Cofre<Herramienta>(15);
        var pociones = new Cofre<Potion>(6);
        Intentar("Agregar Pico", () => herramientas.Agregar(new Herramienta("Pico", 6)));
        Intentar("Agregar Pala", () => herramientas.Agregar(new Herramienta("Pala", 4)));
        Intentar("Agregar Hacha", () => herramientas.Agregar(new Herramienta("Hacha", 7)));
        Intentar("Agregar nulo", () => herramientas.Agregar(null));
        Intentar("Buscar Azada", () => herramientas.Obtener("Azada"));
        Intentar("Buscar Pala", () => herramientas.Obtener("Pala"));
        Intentar("Agregar Fuerza", () => pociones.Agregar(new Potion("Fuerza",
        3)));
        Intentar("Agregar Rapidez", () => pociones.Agregar(new Potion("Rapidez", 3)));
        Console.WriteLine($"Peso herramientas: {herramientas.PesoTotal}/{herramientas.PesoMax}");
        Console.WriteLine($"Peso pociones: {pociones.PesoTotal}/{pociones.PesoMax}");
    }
}
