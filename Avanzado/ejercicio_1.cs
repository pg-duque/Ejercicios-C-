using System;

class Lcg
{
    private uint s;

    public Lcg(uint semilla)
    {
        s = semilla;
    }

    public uint Siguiente()
    {
        unchecked
        {
            s = s * 1103515245u + 12345u;
        }
        return (s >> 16) & 0x7FFF;
    }

    public int Rango(int lo, int hi)
    {
        return lo + (int)(Siguiente() % (uint)(hi - lo + 1));
    }
}

class Program
{
    const int TickMs = 25;
    const int MaxTicks = 30;

    static void Main()
    {
        Lcg rng = new Lcg(42);
        int jefe = 150, jugador = 140;
        bool fase2 = false;
        int[] frames = { 40, 60, 90 };
        int tick = 0, acumulador = 0, realMs = 0, f = 0;
        int proxJugador = 2, proxJefe = 5;

        while (jefe > 0 && jugador > 0 && tick < MaxTicks)
        {
            int dt = frames[f % frames.Length];
            f++;
            acumulador += dt;
            realMs += dt;

            while (acumulador >= TickMs && jefe > 0 && jugador > 0 && tick < MaxTicks)
            {
                tick++;

                if (tick == proxJugador)
                {
                    int dano = 15 + rng.Rango(0, 7);
                    bool crit = rng.Rango(1, 100) <= 25;
                    if (crit) dano *= 2;

                    jefe = Math.Max(0, jefe - dano);
                    proxJugador = tick + 3;
                    string marca = crit ? " CRIT" : "";
                    Console.WriteLine($"t{tick} Cazador golpea {dano}{marca} -> Rathalos {jefe}");

                    if (jefe == 0) break;

                    if (!fase2 && jefe <= 75)
                    {
                        fase2 = true;
                        Console.WriteLine("Rathalos entra en furia");
                    }
                }

                if (tick == proxJefe)
                {
                    // Corregido: añadido punto en 'rng.Rango'
                    int dano = 20 + rng.Rango(0, 5);
                    if (fase2) dano += 8;

                    jugador = Math.Max(0, jugador - dano);
                    proxJefe = tick + (fase2 ? 4 : 5);
                    Console.WriteLine($"t{tick} Rathalos golpea {dano} -> Cazador {jugador}");
                }

                acumulador -= TickMs;
            }
        }

        string resultado = jefe == 0 ? "Rathalos derrotado" : (jugador == 0 ? "Cazador ha caido" : "Combate sin resolver");
        Console.WriteLine($"{resultado} en {tick} ticks, {realMs} ms de frames");
    }
}
