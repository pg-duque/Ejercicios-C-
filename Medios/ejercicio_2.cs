using System;
using System.Collections.Generic;
interface IHabilidad {
    string Nombre { get; }
    int Coste { get; }
    void Aplicar(Personaje usuario, Personaje objetivo);
}
class Personaje {
    public string Nombre { get; }
    public int Vida { get; private set; }
    public int VidaMax { get; }
    public int Energia { get; private set; }
    private readonly List <IHabilidad> habilidades = new List<IHabilidad>();
    public Personaje(string nombre, int vida, int vidaMax, int energia) {
        Nombre = nombre; Vida = vida; VidaMax = vidaMax; Energia = energia;
    }
    public void Aprender(IHabilidad h) { habilidades.Add(h); }
    public void Curar(int cantidad) { Vida = Math.Min(VidaMax, Vida + cantidad); }
    public void RecibirDano(int dano) { Vida = Math.Max(0, Vida - dano); }
    public void Usar(int indice, Personaje objetivo) {
        if (indice < 0 || indice >= habilidades.Count) {
            Console.WriteLine($"{Nombre} no tiene la habilidad {indice}");
            return;
        }
        IHabilidad h = habilidades[indice];
        if (Energia < h.Coste) {
            Console.WriteLine($"{Nombre} no tiene energía para {h.Nombre} ({Energia}/{h.Coste})");
            return;
        }
        Energia -= h.Coste;
        h.Aplicar(this, objetivo);
        Console.WriteLine($"{Nombre} usa {h.Nombre} sobre {objetivo.Nombre}: {objetivo.Nombre} {objetivo.Vida}/{objetivo.VidaMax} PV");
    }
    public override string ToString() { return $"{Nombre} {Vida}/{VidaMax} PV, energia {Energia}";}
}
class MelodiaSanadora : IHabilidad {
    public string Nombre { get { return "Melodia sanadora"; } }
    public int Coste { get { return 30; } }
    public void Aplicar(Personaje usuario, Personaje objetivo) { objetivo.Curar(50); }
}
class Llamarada : IHabilidad {
    public string Nombre { get { return "Llamarada"; } }
    public int Coste { get { return 0; } }
    public void Aplicar (Personaje usuario, Personaje objetivo) { objetivo.RecibirDano(40);
    }
}
class Program {
    static void Main() {
        Personaje barbara = new Personaje("Barbara", 80, 80, 60);
        Personaje diluc = new Personaje("Diluc", 40, 120, 0);
        barbara.Aprender(new MelodiaSanadora());
        diluc.Aprender(new Llamarada());
        barbara.Usar(0, diluc);
        barbara.Usar(0, diluc);
        barbara.Usar(0, diluc);
        barbara.Usar(3, diluc);
        diluc.Usar(0, barbara);
        Console.WriteLine(barbara);
        Console.WriteLine(diluc);
    }
}