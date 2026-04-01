
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var calc = new Calculadora();

        Console.WriteLine("=== Calculadora con Delegados ===");
        Console.WriteLine("Operaciones: 1-Sumar  2-Restar  3-Multiplicar  4-Dividir");
        Console.Write("Seleccione operación: ");
        string opcion = Console.ReadLine();

        Console.Write("Ingrese el primer número: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int b = int.Parse(Console.ReadLine());

        // Asignación dinámica del delegado según la opción
        Calculadora.OperacionMatematica operacion = calc.ObtenerOperacion(opcion);

        if (operacion == null)
        {
            Console.WriteLine("Opción no válida.");
            return;
        }

        // Ejecución usando el delegado
        int resultado = operacion(a, b);
        Console.WriteLine($"Resultado: {resultado}");
    }
}

class Calculadora
{
    public delegate int OperacionMatematica(int a, int b);

    private readonly Dictionary<string, OperacionMatematica> _operaciones;

    public Calculadora()
    {
        _operaciones = new Dictionary<string, OperacionMatematica>
        {
            { "1", Sumar },
            { "2", Restar },
            { "3", Multiplicar },
            { "4", Dividir }
        };
    }

    public OperacionMatematica ObtenerOperacion(string opcion)
    {
        return _operaciones.TryGetValue(opcion, out var op) ? op : null;
    }

    public static int Sumar(int a, int b) => a + b;
    public static int Restar(int a, int b) => a - b;
    public static int Multiplicar(int a, int b) => a * b;
    public static int Dividir(int a, int b)
    {
        if (b == 0) throw new DivideByZeroException("División por cero.");
        return a / b;
    }
}
