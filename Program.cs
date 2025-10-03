using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace CentralidadesGrafo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Proyecto: Cálculo de Métricas de Centralidades en Grafos ===\n");

            // 🔹 Grafo cargado directamente (sin archivos externos)
            Grafo grafo = new Grafo();
            grafo.AgregarArista("A", "B");
            grafo.AgregarArista("A", "C");
            grafo.AgregarArista("B", "C");
            grafo.AgregarArista("C", "D");
            grafo.AgregarArista("D", "E");
            grafo.AgregarArista("E", "F");
            grafo.AgregarArista("C", "F");

            Stopwatch sw = new Stopwatch();

            while (true)
            {
                Console.WriteLine("\n--- Menú ---");
                Console.WriteLine("1) Mostrar nodos");
                Console.WriteLine("2) Mostrar aristas");
                Console.WriteLine("3) Buscar un nodo");
                Console.WriteLine("4) Calcular métricas de centralidad (grado)");
                Console.WriteLine("5) Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        grafo.MostrarNodos();
                        break;

                    case "2":
                        grafo.MostrarAristas();
                        break;

                    case "3":
                        Console.Write("Ingrese el nodo a buscar: ");
                        string nodo = Console.ReadLine();
                        Console.WriteLine(grafo.ContieneNodo(nodo)
                            ? $"✅ El nodo {nodo} existe en el grafo."
                            : $"❌ El nodo {nodo} NO existe en el grafo.");
                        break;

                    case "4":
                        Console.WriteLine("⏳ Calculando métricas...");
                        sw.Restart();
                        grafo.CalcularMetricas("resultados");
                        sw.Stop();
                        Console.WriteLine($"✅ Resultados guardados en la carpeta 'resultados'.");
                        Console.WriteLine($"⏱ Tiempo de ejecución: {sw.ElapsedMilliseconds} ms");
                        break;

                    case "5":
                        Console.WriteLine("👋 Saliendo del programa...");
                        return;

                    default:
                        Console.WriteLine("⚠️ Opción no válida.");
                        break;
                }
            }
        }
    }

    // ==================================================
    // CLASE GRAFO (Lista de Adyacencia)
    // ==================================================
    class Grafo
    {
        private Dictionary<string, List<string>> adjList;

        public int NumeroNodos => adjList.Count;
        public int NumeroAristas => adjList.Sum(kv => kv.Value.Count) / 2;

        public Grafo()
        {
            adjList = new Dictionary<string, List<string>>();
        }

        public void AgregarArista(string u, string v)
        {
            if (!adjList.ContainsKey(u)) adjList[u] = new List<string>();
            if (!adjList.ContainsKey(v)) adjList[v] = new List<string>();
            adjList[u].Add(v);
            adjList[v].Add(u);
        }

        public void MostrarNodos()
        {
            Console.WriteLine("\nNodos del grafo:");
            foreach (var nodo in adjList.Keys)
                Console.WriteLine($"- {nodo}");
        }

        public void MostrarAristas()
        {
            Console.WriteLine("\nAristas del grafo:");
            foreach (var kv in adjList)
                foreach (var v in kv.Value)
                    if (string.Compare(kv.Key, v) < 0)
                        Console.WriteLine($"{kv.Key} - {v}");
        }

        public bool ContieneNodo(string nodo) => adjList.ContainsKey(nodo);

        public void CalcularMetricas(string outputDir)
        {
            if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);

            string path = Path.Combine(outputDir, "metricas.txt");
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("=== Métricas de Centralidad (Grado) ===\n");
                foreach (var kv in adjList)
                {
                    sw.WriteLine($"{kv.Key}: grado {kv.Value.Count}");
                }

                sw.WriteLine("\n=== Resumen ===");
                sw.WriteLine($"Nodos: {NumeroNodos}");
                sw.WriteLine($"Aristas: {NumeroAristas}");
            }
        }
    }
}
