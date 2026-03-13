using DataValidation;
using POOASCIICodes;
using System.Text.RegularExpressions;

namespace POOPIV
{
    public class PIVMercosul : APIV
    {
        private const string RESET = "\x1b[0m";

        public PIVMercosul(string número, 
                    Município município, 
                    string tipo, 
                    StringValidation validar, 
                    StringSanitization sanitizar) : 
            base(número, município, tipo, validar, sanitizar)
        {
            string pattern = @"^[A-Z]{3}\d[A-Z]\d{2}$";
            if (!Regex.IsMatch(input: número, pattern: pattern))
            {
                throw new ArgumentException($"Argumento 'número'='{número}' apresenta formato inválido!");
            }
        }

        public override string Formatar()
        {
            string país = base.ObterPaís();
            string paísColorido = $"{base.ObterCor()}{base.ObterPaís()}{ASCIICodes.RESET}";
            string siglaPaís = base.ObterSiglaPaís();
            string pivMercosul = $"{base.GetNúmero()}";
            string pivMercosulColorido = $"{base.GetTipo()}{pivMercosul}{RESET}";
            int espaços = 0;
            if (país.Length > pivMercosul.Length)
            {
                espaços = ((país.Length - pivMercosul.Length) / 2);
                return $"{paísColorido}\n{new string(' ', espaços)}{pivMercosulColorido}\n{siglaPaís}";
            }

            espaços = ((pivMercosul.Length - país.Length) / 2);
            return $"{new string(' ', espaços)}{paísColorido}\n{pivMercosulColorido}\n{siglaPaís}";
        }

        public override string Obter()
        {
            return Formatar();
        }
    }
}
