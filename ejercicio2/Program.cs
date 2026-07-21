using System;
namespace ejercicio2;
class Program
{
    static void Main()
    {
        // Solicitar dimensiones
        Console.Write("Ingrese el número de filas: ");
        int filas = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el número de columnas: ");
        int columnas = Convert.ToInt32(Console.ReadLine());

        int[,] matriz = new int[filas, columnas];

        // Ingreso de valores
        Console.WriteLine("\n=== Ingreso de valores de la matriz ===");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Elemento [{i},{j}]: ");
                matriz[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        // Mostrar matriz en forma tabular
        Console.WriteLine("\n=== Matriz ingresada ===");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // Búsqueda del mayor y menor con sus posiciones
        int mayor = matriz[0, 0];
        int filaMayor = 0, colMayor = 0;
        int menor = matriz[0, 0];
        int filaMenor = 0, colMenor = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > mayor)
                {
                    mayor = matriz[i, j];
                    filaMayor = i;
                    colMayor = j;
                }
                if (matriz[i, j] < menor)
                {
                    menor = matriz[i, j];
                    filaMenor = i;
                    colMenor = j;
                }
            }
        }

        // Resultados
        Console.WriteLine($"\nValor mayor: {mayor}, encontrado en la posición [fila {filaMayor}, columna {colMayor}]");
        Console.WriteLine($"Valor menor: {menor}, encontrado en la posición [fila {filaMenor}, columna {colMenor}]");
    }
}
