using System;

class EjemplosFor
{
    static void Main()
    {
        // ── 1. TABLA DE MULTIPLICAR ──
        Console.Write("¿Tabla del número? ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"\n── Tabla del {n} ──");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"  {n} × {i,2} = {n * i,4}");

        // ── 2. SUMA ACUMULATIVA (bucle descendente) ──
        int suma = 0;
        Console.WriteLine("\n── Suma del 10 al 1 ──");
        for (int i = 10; i >= 1; i--)
        {
            suma += i;
            Console.Write(i > 1 ? $"{i} + " : $"{i} = {suma}");
        }

        // ── 3. BUCLES ANIDADOS: triángulo de asteriscos ──
        int filas = 5;
        Console.WriteLine("\n\n── Triángulo ──");
        for (int fila = 1; fila <= filas; fila++)    // fila externa
        {
            for (int col = 1; col <= fila; col++)   // columnas = nº fila
                Console.Write("★ ");
            Console.WriteLine();                    // salto de línea
        }

        // ── 4. break y continue ──
        Console.WriteLine("\n── Pares del 1 al 20 (con continue) ──");
        for (int i = 1; i <= 20; i++)
        {
            if (i % 2 != 0) continue;   // salta impares
            if (i == 14) break;      // sale al llegar a 14
            Console.Write($"{i} ");          // → 2 4 6 8 10 12
        }
    }
}
