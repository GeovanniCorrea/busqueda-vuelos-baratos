using System;
using System.Collections.Generic;
using System.Linq;

class Vuelo
{
    public string Destino { get; set; }
    public double Precio { get; set; }
    public string Fecha { get; set; }
    public bool Disponible { get; set; }

    public Vuelo(string destino, double precio, string fecha, bool disponible)
    {
        Destino = destino;
        Precio = precio;
        Fecha = fecha;
        Disponible = disponible;
    }

    public void Mostrar()
    {
        Console.WriteLine($"Destino: {Destino} | Precio: ${Precio} | Fecha: {Fecha} | Disponible: {Disponible}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Vuelo> vuelos = new List<Vuelo>();

        // Base de datos simulada
        vuelos.Add(new Vuelo("Quito", 120, "10/05/2026", true));
        vuelos.Add(new Vuelo("Guayaquil", 80, "12/05/2026", true));
        vuelos.Add(new Vuelo("Cuenca", 95, "15/05/2026", false));
        vuelos.Add(new Vuelo("Quito", 70, "18/05/2026", true));

        int opcion;

        do
        {
            Console.WriteLine("\n--- SISTEMA DE VUELOS ---");
            Console.WriteLine("1. Ver todos los vuelos");
            Console.WriteLine("2. Buscar vuelo más barato");
            Console.WriteLine("3. Buscar por destino");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\nLista de vuelos:");
                    foreach (var vuelo in vuelos)
                    {
                        vuelo.Mostrar();
                    }
                    break;

                case 2:
                    var barato = vuelos.OrderBy(v => v.Precio).First();
                    Console.WriteLine("\nVuelo más barato:");
                    barato.Mostrar();
                    break;

                case 3:
                    Console.Write("Ingrese destino: ");
                    string destino = Console.ReadLine();

                    var resultados = vuelos.Where(v => v.Destino.ToLower() == destino.ToLower());

                    Console.WriteLine("\nResultados:");
                    foreach (var vuelo in resultados)
                    {
                        vuelo.Mostrar();
                    }
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

        } while (opcion != 4);
    }
}