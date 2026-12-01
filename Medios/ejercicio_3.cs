using System;

enum Estado { Dormido, Despierto, Carga, Embiste, Exhausto }

class Golem
{
    public Estado Actual { get; private set; } = Estado.Dormido;
    private int contador = 0;

    public void Actualizar(int distancia)
    {
        switch (Actual)
        {
            case Estado.Dormido:
                if (distancia <= 10) Actual = Estado.Despierto;
                break;
            case Estado.Despierto:
                if (distancia > 10) Actual = Estado.Dormido;
                else if (distancia <= 4)
                {
                    Actual = Estado.Carga;
                    contador = 0;
                }
                break;
            case Estado.Carga:
                if (distancia > 4)
                {
                    Actual = Estado.Despierto;
                    contador = 0;
                }
                else
                {
                    contador++;
                    if (contador >= 3) Actual = Estado.Embiste;
                }
                break;
            case Estado.Embiste:
                Actual = Estado.Exhausto;
                break;
            case Estado.Exhausto:
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        int[] distancias = { 15, 11, 9, 6, 4, 4, 7, 3, 3, 3, 2, 0, 0 };
        Golem g = new Golem();

        for (int i = 0; i < distancias.Length; i++)
        {
            // 2. Se cambió 'c' por 'g' en todas estas líneas
            Estado antes = g.Actual;
            g.Actualizar(distancias[i]);

            if (antes == g.Actual)
                Console.WriteLine($"t{i + 1} d={distancias[i]}: {antes}");
            else
                Console.WriteLine($"t{i + 1} d={distancias[i]}: {antes} -> {g.Actual}");

            if (g.Actual == Estado.Embiste)
                Console.WriteLine(" EMBESTIDA");
        }
    }
}
