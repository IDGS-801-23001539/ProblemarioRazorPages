using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProblemarioRazorPages.Pages
{
    public class Programa4Model : PageModel
    {
        public List<int> numeros { get; set; } = new();
        public List<int> ordenados { get; set; } = new();

        public int suma { get; set; }
        public double promedio { get; set; }
        public string moda { get; set; } = "";
        public double mediana { get; set; }

        public void OnGet()
        {
            Generar();
        }

        public void OnPost()
        {
            Generar();
        }

        private void Generar()
        {
            Random rnd = new Random();
            numeros = new List<int>();

            for (int i = 0; i < 20; i++)
            {
                numeros.Add(rnd.Next(0, 101));
            }

            Calcular();
        }

        private void Calcular()
        {
            // Suma
            suma = numeros.Sum();

            // Promedio
            promedio = numeros.Average();

            // Ordenar
            ordenados = numeros.OrderBy(x => x).ToList();

            // Mediana
            int mid = ordenados.Count / 2;

            if (ordenados.Count % 2 == 0)
                mediana = (ordenados[mid - 1] + ordenados[mid]) / 2.0;
            else
                mediana = ordenados[mid];

            // Moda
            var grupos = numeros
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ToList();

            int max = grupos.First().Count();

            var modas = grupos
                .Where(g => g.Count() == max)
                .Select(g => g.Key);

            moda = string.Join(", ", modas);
        }
    }
}