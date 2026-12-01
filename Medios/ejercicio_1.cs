using System;
using System.Collections.Generic;
abstract class Pokemon {
    public string Nombre { get; }
    public int Vida { get; protected set; }
    protected Pokemon(string nombre, int vida) { Nombre = nombre; Vida = vida; }
    public bool EstaVivo { get { return Vida > 0; } }
    public abstract int Ataque();
    public virtual void RecibirDano(int dano) { Vida = Math.Max(0, Vida - dano); }
    public override string ToString() { return $"{Nombre} ({GetType().Name}) {Vida} PV";}
}
class Roca : Pokemon {
    private readonly int defensa;
    public Roca(string nombre, int vida, int defensa) : base(nombre, vida) { this.defensa = defensa; }
    public override int Ataque() { return 25; }
    public override void RecibirDano(int dano) { base.RecibirDano(Math.Max(1, dano - defensa)); }
}
class Electrico : Pokemon {
    private int carga;
    public Electrico(string nombre, int vida, int carga) : base(nombre, vida) { this.carga = carga; }
    public override int Ataque() {
        if (carga >= 10) { carga -= 10; return 40; }
        return 4;
    }
}
sealed class Salvaje : Pokemon {
    public Salvaje(string nombre, int vida) : base (nombre, vida) { }
    public override int Ataque() { return 14; }
}
class Program {
    static void Main() {
        var equipo = new List<Pokemon> { new Roca("Onix", 120, 6), new Electrico("Pikachu", 60, 25) };
        Pokemon salvaje = new Salvaje("Snorlax", 160);
        for (int ronda = 1; ronda <= 10; ronda++) {
            foreach (Pokemon p in equipo) {
                int golpe = p.Ataque();
                salvaje.RecibirDano(golpe);
                Console.WriteLine($"R{ronda} {p.Nombre} ataca {golpe} -> {salvaje.Nombre} {salvaje.Vida} PV");
                if (!salvaje.EstaVivo) {
                    Console.WriteLine($"{salvaje.Nombre} ha muerto en la ronda {ronda}");
                    Console.WriteLine("Supervivientes:");
                    foreach (Pokemon s in equipo) if (s.EstaVivo) Console.WriteLine(" " + s);
                    return;
                }
            }
            Pokemon objetivo = equipo.Find(p => p.EstaVivo);
            if (objetivo == null) { Console.WriteLine("Los pokemon han caido");
            return; }
            int ataque = salvaje.Ataque();
            objetivo.RecibirDano(ataque);
            Console.WriteLine($"R{ronda} {salvaje.Nombre} ataca {ataque} -> {objetivo.Nombre} {objetivo.Vida} PV");
        }
    }
}