using System;
using System.Collections.Generic;
using System.Linq;

namespace CampañaVacunacion
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Crear el universo de 500 ciudadanos
            HashSet<string> universo = new HashSet<string>();
            for (int i = 1; i <= 500; i++) universo.Add($"Ciudadano {i}");

            // 2. Crear conjunto de 75 vacunados con Pfizer (Ciudadanos 1 al 75)
            HashSet<string> pfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++) pfizer.Add($"Ciudadano {i}");

            // 3. Crear conjunto de 75 vacunados con AstraZeneca (Ciudadanos 50 al 125)
            // Nota: Del 50 al 75 se cruzan, simulando que tienen ambas dosis.
            HashSet<string> astraZeneca = new HashSet<string>();
            for (int i = 50; i <= 125; i++) astraZeneca.Add($"Ciudadano {i}");

            // --- OPERACIONES DE CONJUNTOS ---

            // A. Ciudadanos que NO se han vacunado (Universo - (Pfizer U AstraZeneca))
            HashSet<string> todosVacunados = new HashSet<string>(pfizer);
            todosVacunados.UnionWith(astraZeneca); 
            
            HashSet<string> noVacunados = new HashSet<string>(universo);
            noVacunados.ExceptWith(todosVacunados);

            // B. Ciudadanos con ambas dosis (Intersección: Pfizer ∩ AstraZeneca)
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // C. Solo Pfizer (Diferencia: Pfizer - AstraZeneca)
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // D. Solo AstraZeneca (Diferencia: AstraZeneca - Pfizer)
            HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca);
            soloAstraZeneca.ExceptWith(pfizer);

            // --- MOSTRAR RESULTADOS ---
            MostrarResultados("Ciudadanos no vacunados", noVacunados.Take(10)); // Muestra los primeros 10
            Console.WriteLine($"Total: {noVacunados.Count}");

            MostrarResultados("Ciudadanos con ambas dosis", ambasDosis);
            Console.WriteLine($"Total: {ambasDosis.Count}");

            MostrarResultados("Solo Pfizer", soloPfizer.Take(10));
            Console.WriteLine($"Total: {soloPfizer.Count}");

            MostrarResultados("Solo AstraZeneca", soloAstraZeneca.Take(10));
            Console.WriteLine($"Total: {soloAstraZeneca.Count}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void MostrarResultados(string titulo, IEnumerable<string> lista)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            foreach (var item in lista)
            {
                Console.WriteLine(item);
            }
        }
    }
}