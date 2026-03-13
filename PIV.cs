using DataValidation;
using System.Text.RegularExpressions;

namespace POOPIV
{
    public class PIV : APIV
    {
        public PIV(string número,
                    Município município,
                    string tipo, 
                    StringValidation validar, 
                    StringSanitization sanitizar) : 
            base(número, município, tipo, validar, sanitizar)
        {
            string pattern = @"^[A-Z]{3}-?\d{4}$";
            if (!Regex.IsMatch(input: número, pattern: pattern))
            {
                throw new ArgumentException($"Argumento 'número'='{número}' apresenta formato inválido!");
            }
        }

        public override string Formatar()
        {
            string município = base.ObterMunicípio();
            string piv = $"{base.GetNúmero().Substring(0, 3) }-{ base.GetNúmero().Substring(3)}";
            int espaços = (município.Length - piv.Length) / 2;

            return $"{município}\n{new string(' ', espaços)}{piv}";
        }

        public override string Obter()
        {
            return Formatar();
        }
    }
}
