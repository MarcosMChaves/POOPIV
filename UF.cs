using DataValidation;

namespace POOPIV
{
    public class UF
    {
        private readonly string Nome;
        private readonly string Sigla;
        private readonly País País;
        private readonly StringValidation Validar;
        private readonly StringSanitization Sanitizar;

        public UF(string nome, string sigla, País país, StringValidation validar, StringSanitization sanitizar)
        {
            País = país ?? throw new ArgumentNullException(nameof(país));

            Validar = validar ?? throw new ArgumentNullException(nameof(validar));
            Sanitizar = sanitizar ?? throw new ArgumentNullException(nameof(sanitizar));

            string sanitizedNome = Sanitizar.SanitizeData(data: nome);
            string sanitizedSigla = Sanitizar.SanitizeData(data: sigla);

            if (!Validar.ValidateData(data: sanitizedNome))
            {
                throw new ArgumentException($"Argumento 'nome'='{nome}' inválido!");
            }
            if (!Validar.ValidateData(data: sanitizedSigla) ||
                sanitizedSigla.Length != 2)
            {
                throw new ArgumentException($"Argumento 'sigla'='{sigla}' inválido!");
            }

            Nome = sanitizedNome;
            Sigla = sanitizedSigla.ToUpper();
        }

        private string FormatarSigla()
        {
            return $"{Sigla}";
        }
        public string ObterSigla()
        {
            return FormatarSigla();
        }

        public string ObterPaís()
        {
            return País.GetPaís();
        }
        public string ObterSiglaPaís()
        {
            return País.GetSigla();
        }
        public string ObterCorPaís()
        {
            return País.GetCor();
        }
    }
}
