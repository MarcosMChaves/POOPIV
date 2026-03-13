using DataValidation;
using POOASCIICodes;
using System.Text.RegularExpressions;

namespace POOPIV
{
    public class PIVMercosulMunicípio : PIVMercosul
    {
        private const string RESET = "\x1b[0m";

        public PIVMercosulMunicípio(string número, 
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
            string município = base.ObterMunicípio();
            string siglaPaís = base.ObterSiglaPaís();
            string municípioColorido = $"{base.ObterCor()}{município}{ASCIICodes.RESET}";
            string pivMercosul = $"{base.GetNúmero()}";
            string pivMercosulColorido = $"{base.GetTipo()}{pivMercosul}{RESET}";
            int espaços = 0;
            if (município.Length > pivMercosul.Length)
            {
                espaços = ((município.Length - pivMercosul.Length) / 2);
                return $"{municípioColorido}\n{new string(' ', espaços)}{pivMercosulColorido}\n{siglaPaís}";
            }

            espaços = ((pivMercosul.Length - município.Length) / 2);
            return $"{new string(' ', espaços)}{municípioColorido}\n{pivMercosulColorido}\n{siglaPaís}";
        }

        public override string Obter()
        {
            return Formatar();
        }
    }
}
