using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Practica02ColaAsignacionAsientos
{
    // ==========================
    // CLASE PERSONA (POO)
    // ==========================
    public class Persona
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }

        public Persona(string cedula, string nombre)
        {
            Cedula = cedula;
            Nombre = nombre;
        }

        public override string ToString()
        {
            return $"{Cedula} - {Nombre}";
        }
    }

    // ==========================
    // CLASE SISTEMA (POO)
    // Maneja cola + asientos + reportería
    // ==========================
    public class SistemaAsientos
    {
        private readonly int capacidad;
        private readonly Queue<Persona> cola;
        private readonly Persona[] asientos;
        private int vendidos;

        public SistemaAsientos(int capacidadAsientos)
        {
            capacidad = capacidadAsientos;
            cola = new Queue<Persona>();
            asientos = new Persona[capacidad];
            vendidos = 0;
        }

        // Encolar persona (llegada)
        public void RegistrarPersona(Persona p)
        {
            cola.Enqueue(p);
        }

        // Asignar el siguiente asiento disponible (FIFO)
        public bool AsignarSiguienteAsiento(out string mensaje)
        {
            if (vendidos >= capacidad)
            {
                mensaje = "❌ No hay asientos disponibles. Ya se vendieron todos.";
                return false;
            }

            if (cola.Count == 0)
            {
                mensaje = "⚠️ No hay personas en la cola.";
                return false;
            }

            Persona atendida = cola.Dequeue();
            asientos[vendidos] = atendida;
            vendidos++;

            mensaje = $"✅ Asiento #{vendidos} asignado a: {atendida}";
            return true;
        }

        // Asignar todos los asientos posibles hasta llenar o terminar cola
        public void AsignarTodosLosAsientos(out int asignados)
        {
            asignados = 0;
            while (vendidos < capacidad && cola.Count > 0)
            {
                asientos[vendidos] = cola.Dequeue();
                vendidos++;
                asignados++;
            }
        }

        // Reportería: mostrar cola
        public void ReporteCola()
        {
            Console.WriteLine("\n=== REPORTERÍA: PERSONAS EN COLA (ESPERA) ===");
            if (cola.Count == 0)
            {
                Console.WriteLine("No hay personas en la cola.");
                return;
            }

            int i = 1;
            foreach (var p in cola)
            {
                Console.WriteLine($"{i}. {p}");
                i++;
            }
        }

        // Reportería: mostrar asientos
        public void ReporteAsientos()
        {
            Console.WriteLine("\n=== REPORTERÍA: ESTADO DE ASIENTOS ===");

            for (int i = 0; i < capacidad; i++)
            {
                if (asientos[i] == null)
                    Console.WriteLine($"Asiento #{i + 1}: [Disponible]");
                else
                    Console.WriteLine($"Asiento #{i + 1}: {asientos[i]}");
            }
        }

        // Estado general del sistema
        public void Estado()
        {
            Console.WriteLine("\n=== ESTADO DEL SISTEMA ===");
            Console.WriteLine($"Personas en cola: {cola.Count}");
            Console.WriteLine($"Asientos vendidos: {vendidos}");
            Console.WriteLine($"Asientos disponibles: {capacidad - vendidos}");
        }

        // Medir tiempo de ejecución para N asignaciones (si hay cola y asientos)
        public void MedirTiempoAsignacion(int n)
        {
            Console.WriteLine("\n=== ANÁLISIS: TIEMPO DE EJECUCIÓN (Stopwatch) ===");

            if (n <= 0)
            {
                Console.WriteLine("❌ El número de asignaciones debe ser mayor a 0.");
                return;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            int realizadas = 0;
            for (int i = 0; i < n; i++)
            {
                if (vendidos >= capacidad || cola.Count == 0) break;

                asientos[vendidos] = cola.Dequeue();
                vendidos++;
                realizadas++;
            }

            sw.Stop();

            Console.WriteLine($"Asignaciones realizadas: {realizadas}");
            Console.WriteLine($"Tiempo total: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Tiempo total: {sw.ElapsedTicks} ticks");
        }
    }

    // ==========================
    // PROGRAMA PRINCIPAL (MENÚ)
    // ==========================
    class Program
    {
        static void Main(string[] args)
        {
            SistemaAsientos sistema = new SistemaAsientos(30);

            int opcion;
            do
            {
                Console.WriteLine("\n==============================================");
                Console.WriteLine("  PRÁCTICA #02 - ASIGNACIÓN DE 30 ASIENTOS");
                Console.WriteLine("        Estructura utilizada: COLA (FIFO)");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Registrar persona (Encolar)");
                Console.WriteLine("2. Asignar siguiente asiento (Desencolar)");
                Console.WriteLine("3. Asignar todos los asientos posibles");
                Console.WriteLine("4. Reportería: Ver cola");
                Console.WriteLine("5. Reportería: Ver asientos");
                Console.WriteLine("6. Medir tiempo de ejecución (asignación)");
                Console.WriteLine("7. Estado del sistema");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Ingrese un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        RegistrarPersonaMenu(sistema);
                        break;

                    case 2:
                        if (sistema.AsignarSiguienteAsiento(out string msg))
                            Console.WriteLine(msg);
                        else
                            Console.WriteLine(msg);
                        break;

                    case 3:
                        sistema.AsignarTodosLosAsientos(out int asignados);
                        Console.WriteLine($"✅ Asientos asignados en esta operación: {asignados}");
                        break;

                    case 4:
                        sistema.ReporteCola();
                        break;

                    case 5:
                        sistema.ReporteAsientos();
                        break;

                    case 6:
                        Console.Write("¿Cuántas asignaciones desea medir? (ej: 30): ");
                        if (int.TryParse(Console.ReadLine(), out int n))
                            sistema.MedirTiempoAsignacion(n);
                        else
                            Console.WriteLine("❌ Número inválido.");
                        break;

                    case 7:
                        sistema.Estado();
                        break;

                    case 8:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }

            } while (opcion != 8);
        }

        static void RegistrarPersonaMenu(SistemaAsientos sistema)
        {
            Console.Write("Ingrese cédula: ");
            string cedula = Console.ReadLine()?.Trim();

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(cedula) || string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("❌ Cédula y nombre no pueden estar vacíos.");
                return;
            }

            Persona p = new Persona(cedula, nombre);
            sistema.RegistrarPersona(p);

            Console.WriteLine($"✅ Persona registrada en cola: {p}");
        }
    }
}