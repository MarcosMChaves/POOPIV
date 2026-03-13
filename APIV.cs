using DataValidation;
using System.Text.RegularExpressions;

namespace POOPIV
{
    public abstract class APIV
    {
        private readonly string Número;
        private readonly Município Município;
        private readonly string Tipo;
        private readonly StringValidation Validar;
        private readonly StringSanitization Sanitizar;

        public APIV(string número, 
                    Município município,
                    string tipo, 
                    StringValidation validar, 
                    StringSanitization sanitizar)
        {
            Validar = validar ?? throw new ArgumentNullException($"Argumento 'validar' não pode ser nulo!");
            Sanitizar = sanitizar ?? throw new ArgumentNullException($"Argumento 'sanitizar' não pode ser nulo!");

            Município = município ?? throw new ArgumentNullException($"Argumento 'país' não pode ser nulo!");
            Tipo = tipo;

            string sanitizedNúmero = Sanitizar.SanitizeData(data: número);

            if (!Validar.ValidateData(data: sanitizedNúmero))
            {
                throw new ArgumentException($"Argumento 'número'='{número}' inválido! Permitidos caracteres [0-9|A-Z]");
            }

            Número = sanitizedNúmero.ToUpper();
        }

        public string GetNúmero() 
        {
            return Número;
        }

        public string ObterPaís()
        {
            return Município.ObterPaísParaPIVMercosul();
        }
        public string ObterSiglaPaís()
        {
            return Município.ObterSiglaPaísParaPIVMercosul();
        }
        public string ObterCor()
        {
            return Município.ObterCorPaísParaPIVMercosul();
        }

        public string GetTipo()
        {
            return Tipo;
        }
        public string ObterMunicípio()
        {
            return Município.ObterMunicípioParaPIV();
        }

        public abstract string Formatar();
        public abstract string Obter();
    }
}
