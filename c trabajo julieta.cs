using System;
using System.Globalization;

class Program
{
    // Actividad Práctica: Gestión de Calificaciones (Matriz 5x3)
    // Estudiante: Evelin Julieta Duque Trujillo
    // Asignatura: Estructuras de Datos I

    static void Main()
    {
        const int numEstudiantes = 5;
        const int numCortes = 3;
        const double umbralAprobacion = 3.0;

        double[,] calificaciones = new double[numEstudiantes, numCortes];

        Console.WriteLine("==============================================================");
        Console.WriteLine("  SISTEMA DE CALIFICACIONES - EVELIN JULIETA DUQUE TRUJILLO");
        Console.WriteLine("==============================================================\n");

        // 1. Captura por teclado y 2. Validación de notas entre 0 y 5
        for (int fila = 0; fila < numEstudiantes; fila++)
        {
            Console.WriteLine($"Registrando notas del Estudiante {fila + 1}:");
            for (int col = 0; col < numCortes; col++)
            {
                double notaIngresada;
                while (true)
                {
                    Console.Write($"  - Corte {col + 1} [0.0 - 5.0]: ");
                    string? texto = Console.ReadLine()?.Replace(',', '.');

                    if (double.TryParse(
                            texto,
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out notaIngresada) &&
                        notaIngresada >= 0.0 &&
                        notaIngresada <= 5.0)
                    {
                        break;
                    }

                    Console.WriteLine("    ¡Valor inválido! Debe ser un número entre 0 y 5.");
                }
                calificaciones[fila, col] = notaIngresada;
            }
            Console.WriteLine();
        }

        // 3. Mostrar la matriz completa
        Console.WriteLine("--- Matriz de Calificaciones (5x3) ---");
        Console.WriteLine("ID\t\tCorte 1\tCorte 2\tCorte 3");
        for (int fila = 0; fila < numEstudiantes; fila++)
        {
            Console.Write($"Estudiante {fila + 1}\t");
            for (int col = 0; col < numCortes; col++)
            {
                Console.Write($"{calificaciones[fila, col]:F2}\t");
            }
            Console.WriteLine();
        }

        // 4, 5, 6 y 7. Promedios individuales, mejor estudiante, promedio general y conteo
        double acumuladoTotal = 0.0;
        int totalAprobados = 0;
        int totalReprobados = 0;
        int indiceMejorEstudiante = 0;
        double promedioMaximo = double.MinValue;

        Console.WriteLine("\n--- Promedio y Estado por Estudiante ---");
        for (int fila = 0; fila < numEstudiantes; fila++)
        {
            double sumaFilas = 0.0;
            for (int col = 0; col < numCortes; col++)
            {
                sumaFilas += calificaciones[fila, col];
            }

            double promedioActual = sumaFilas / numCortes;
            acumuladoTotal += sumaFilas;

            bool aprueba = promedioActual >= umbralAprobacion;
            if (aprueba)
                totalAprobados++;
            else
                totalReprobados++;

            if (promedioActual > promedioMaximo)
            {
                promedioMaximo = promedioActual;
                indiceMejorEstudiante = fila;
            }

            string etiquetaEstado = aprueba ? "Aprobado" : "Reprobado";
            Console.WriteLine($"Estudiante {fila + 1}: {promedioActual:F2} ({etiquetaEstado})");
        }

        double promedioGrupo = acumuladoTotal / calificaciones.Length;

        // 8. Promedio de cada corte académico
        Console.WriteLine("\n--- Promedio por Corte Académico ---");
        for (int col = 0; col < numCortes; col++)
        {
            double sumaColumna = 0.0;
            for (int fila = 0; fila < numEstudiantes; fila++)
            {
                sumaColumna += calificaciones[fila, col];
            }
            Console.WriteLine($"Corte {col + 1}: {sumaColumna / numEstudiantes:F2}");
        }

        // Consolidado final
        Console.WriteLine("\n--- Consolidado del Curso ---");
        Console.WriteLine($"Promedio general: {promedioGrupo:F2}");
        Console.WriteLine($"Aprobados: {totalAprobados} | Reprobados: {totalReprobados}");
        Console.WriteLine($"Mejor promedio: Estudiante {indiceMejorEstudiante + 1} con {promedioMaximo:F2}");
    }
}