using System;
using System.Collections.Generic;
class Nombre
{
    public string Valor; public Nombre(string v) { Valor = v; } 
}
class Posicion
{
    public int X, Y; public Posicion(int x, int y) { X = x; Y = y; } 
}
class Velocidad
{
    public int Dx, Dy; public Velocidad(int dx, int dy) { Dx = dx; Dy = dy; }
}
class Pesado{}
class Enemigo{}
interface IAlmacen { void Quitar(int id); }
class Almacen<T> : IAlmacen where T : class
{
    private readonly SortedDictionary<int, T> datos = new SortedDictionary<int, T>();
    public void Poner(int id, T c) { datos [id] = c; }
    public bool Tiene(int id) { return datos.ContainsKey(id); }
    public T Obtener(int id) { return datos[id]; }
    public void Quitar(int id) {datos.Remove(id);}
}
class Mundo
{
    private readonly Dictionary<Type, IAlmacien> almacenes = new Dictionary<Type, IAlmacen>();
    private readonly List<int> vivos = new List<int>();
    private int siguiente = 0;
    public int Vivos { get { return vivos.Count; } }
    public int Crear() {vivos.Add(siguiente); return siguiente++; }
    public Almacen<T> De<T>() where T : class
    {
        IAlmacen a;
        if (!almacenes.TryGetValue(typeof(T), out a)) { a = new Almacen<T>(); 
        almacenes[typeof(T)] = a;}
        return (Almacen<T>)a;
    }
    public void Anadir<T>(int id, T componente) where T: class { De<T>().Poner(id, componente); }
    public IEnumerable<(int id, A a, B b)> Consulta<A, B>()where A : class where B : class
    {
        Almacen<A> sa = De<A>();
        Almacen<B> sb = De<B>();
        foreach (int id in vivos)
            if (sa.Tiene(id) && sb.Tiene(id)) yield return (id, sa.Obtener(id), sb.Obtener(id));

    } 
    public void Destruir(int id)
    {
        vivos.Remove(id);
        foreach (IAlmacen a in almacenes.Values) a.Quitar(id);
    }
    
}
class Program
{
    static void Gravedad(Mundo m)
    {
        foreach (var (id, v, p) in m.Consulta<Velocidad, Pesado>()) v.Dy -= 2;
    }
    static void Movimiento(Mundo m)
    {
        foreach (var (id, pos, v) in m.Consulta<Posicion, Velocidad>())
        {
            pos.X += v.Dx; pos.Y += v.Dy;
            if (pos.Y < 0) { pos.Y = 0; v.Dy = 0; }
        }
    }
    static void Limpieza(Mundo m)
    {
        var eliminar = new List<int>();
        foreach (var (id, pos, e) in m.Consulta<Posicion, Enemigo>())
            if (pos.X < 4) eliminar.Add(id);
        foreach (int id in eliminar)
        {
            Console.WriteLine("  " + m.De<Nombre>().Obtener(id).Valor + " destruido");
            m.Destruir(id);
        }
    }   
    static void Main()
    {
        Mundo mundo = new Mundo();
        int sonic = mundo.Crear(), badnik = mundo.Crear(), anillo = mundo.Crear(), plataforma = mundo.Crear();
        mundo.Anadir(sonic, new Nombre("Sonic")); mundo.Anadir(sonic, new Posicion(0, 4));
        mundo.Anadir(sonic, new Velocidad(1, 0)); mundo.Anadir(son)
    }
}