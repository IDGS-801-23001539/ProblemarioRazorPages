using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProblemarioRazorPages.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty] public double a { get; set; }
        [BindProperty] public double b { get; set; }
        [BindProperty] public double x { get; set; }
        [BindProperty] public double y { get; set; }
        [BindProperty] public int n { get; set; }

        public double resultado { get; set; }
        public string formula { get; set; } = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            formula = ConstruirFormula(a, b, x, y, n);
            resultado = CalcularBinomio(a, b, x, y, n);
        }

        private string ConstruirFormula(double a, double b, double x, double y, int n)
        {
            string f = "(ax + by)^" + n + " = ";

            for (int k = 0; k <= n; k++)
            {
                double coef = Factorial(n) / (Factorial(k) * Factorial(n - k));

                int exp1 = n - k;
                int exp2 = k;

                f += $"{coef}(ax)^{exp1}(by)^{exp2}";

                if (k < n)
                    f += " + ";
            }

            return f;
        }

        private double CalcularBinomio(double a, double b, double x, double y, int n)
        {
            double suma = 0;

            for (int k = 0; k <= n; k++)
            {
                double coef = Factorial(n) / (Factorial(k) * Factorial(n - k));

                double termino = coef *
                                 Math.Pow(a * x, n - k) *
                                 Math.Pow(b * y, k);

                suma += termino;
            }

            return suma;
        }

        private double Factorial(int num)
        {
            double fact = 1;

            for (int i = 1; i <= num; i++)
            {
                fact *= i;
            }

            return fact;
        }
    }
}