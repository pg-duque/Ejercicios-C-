using System;
class Program {
    static int Mitigar(int dano, int armaduraPct) { return dano -dano * armaduraPct / 100; }
    static int Restar(int vida, int dano) {return Math.Max(0, vida - dano); }
    static void Main() {
        string heroe = "Reinhardt", enemigo = "Reaper";
        int vidaHeroe = 110, vidaEnemigo = 80, armadura = 30;
        int[] golpesHeroe = {20, 0, 30, 25, 40};
        int[] golpesEnemigo = {20, 50, 33, 45, 60};
        for (int i = 0; i <= 4; i++) {
            int turno = i + 1;
            vidaEnemigo = Restar(vidaEnemigo, golpesHeroe[i]);
            string accion = golpesHeroe[i] == 0 ? "falla" : "golpea " + golpesHeroe[i];
            string linea = $"Turno {turno}: {heroe} {accion} -> {enemigo} {vidaEnemigo} PV";
            if (vidaEnemigo == 0) {
                Console.WriteLine(linea);
                Console.WriteLine($"{enemigo} ha caido en el turno {turno}");
                break;
            }
            int dano = Mitigar(golpesEnemigo[i], armadura);
            vidaHeroe = Restar(vidaHeroe, dano);
            Console.WriteLine(linea + $" | {enemigo} golpea {dano} -> {heroe} {vidaHeroe} PV");
            if (vidaHeroe == 0) {
                Console.WriteLine($"{heroe} ha caido en el turno {turno}");
                break;
            }
        }
    }
}