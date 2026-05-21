using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProblemarioRazorPages.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public decimal peso { get; set; }
        [BindProperty]
        public decimal altura { get; set; }

        public decimal IMC = 0;

        public string resultado = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            decimal pe = peso;
            decimal al = altura;

            IMC = pe / (al * al);

        if (IMC < 18 )
            {
                resultado = "Peso Bajo";
            }
            else if (IMC >= 18 && IMC < 25)
            {
                resultado = "Peso Normal";
            }
        else if (IMC >=25 && IMC<27)
            {
                resultado = "Sobre Peso";
            }
        else if (IMC >=27 && IMC <30)
            {
                resultado = "Obesidad Grado 1";
            }
        else if(IMC >=30 && IMC <40)
            {
                resultado = "Obesidad Grado 2";
            }
        else 
            {
                resultado = "Obesidad Grado 3";
            }

        }
    }
}
