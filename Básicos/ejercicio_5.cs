using System;
class Program {
    const int Limite = 2;
    static void Mover(char orden, ref int x, ref int y) {
        int nx = x, ny = y;
        switch (orden) {
            case 'N': ny++; break;
            case 'S': ny--; break;
            case 'E': nx++; break;
            case 'W': nx--; break;
            default:
                Console.WriteLine($"{orden} -> comando invalido");
                return;
        }
        if (Math.Abs(nx) > Limite || Math.Abs(ny) > Limite) {
            Console.WriteLine($"{orden} -> bloqueado en ({x},{y})");
            return;
        }
        x = nx; y = ny;
        Console.WriteLine($"{orden} -> ({x},{y})");
    }
    static int Manhattan(int x1, int y1, int x2, int y2) {
        return Math.Abs(x1 -x2) + Math.Abs(y1 - y2);
    }
    static void Main() {
        int x = 0, y = 0;
        string ordenes = "EEENNNWWWWWSQ";
        foreach (char o in ordenes) Mover(o, ref x, ref y);
        Console.WriteLine($"Posicion final: ({x},{y})");
        Console.WriteLine($"Distancia Manhattan a (2, -2): {Manhattan(x, y, 2, -2)}");
    }
}