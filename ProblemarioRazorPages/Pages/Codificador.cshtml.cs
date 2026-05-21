using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProblemarioRazorPages.Pages
{
    public class CodificadorModel : PageModel
    {
        [BindProperty]
        public String? mensaje { get; set; } = "";
        [BindProperty]
        public String resultado { get; set; } = "";
        [BindProperty]
        public int n { get; set; }
        public void OnGet()
        {
        }

        
        public void OnPostCifrar()
        {
            if (!string.IsNullOrEmpty(mensaje))
            {
                resultado = Cesar(mensaje, n);
            }
        }


        public void OnPostDescifrar()
        {
            if (!string.IsNullOrEmpty(mensaje))
            {
                resultado = Cesar(mensaje, -n);
            }
        }

        private string Cesar(string texto, int shift)
        {
            if (texto == null)
            {
                return "Escribe un mensaje";
            }

            texto = texto.ToUpper();

            string res = "";

            foreach (char c in texto)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    int pos = c - 'A';

                    int nuevaPos = ((pos + shift) % 26 + 26) % 26;

                    res += (char)(nuevaPos + 'A');
                }
                else
                {
                    res += c;
                }
            }

            return res;
        }
    }
}
