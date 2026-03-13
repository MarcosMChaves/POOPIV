using DataValidation;
using POOASCIICodes;

namespace POOPIV
{
    public class País
    {
        private readonly string Nome;
        private readonly string Sigla;
        private readonly string Cor;
        private readonly StringValidation Validar;
        private readonly StringSanitization Sanitizar;

        public País(string nome, string sigla, StringValidation validar, StringSanitization sanitizar, string cor=ASCIICodes.BACKGROUND_BLACK)
        {
            Validar = validar ?? throw new ArgumentNullException($"País: Argumento 'validar' não pode ser nulo!");
            Sanitizar = sanitizar ?? throw new ArgumentNullException($"País: Argumento 'sanitizar' não pode ser nulo!");
            Cor = cor;

            string sanitizedNome = Sanitizar.SanitizeData(data: nome);
            string sanitizedSigla = Sanitizar.SanitizeData(data: sigla);

            if (!Validar.ValidateData(data: sanitizedNome) ||
                !Validar.ValidateData(data: sanitizedSigla))
            {
                throw new ArgumentException($"Argumentos 'nome'='{nome}' E/OU ´sigla´=´{sigla}´ inválidos!");
            }

            Nome = sanitizedNome;
            Sigla = sanitizedSigla.ToLower();
        }

        public string GetPaís()
        {
            return Nome;
        }
        public string GetSigla()
        {
            return Sigla;
        }

        public string GetCor()
        {
            return Cor;
        }
    }
}
