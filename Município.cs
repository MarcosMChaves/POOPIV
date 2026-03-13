using DataValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace POOPIV
{
    public class Município
    {
        private readonly string Nome;
        private readonly UF UF;
        private readonly StringValidation Validar;
        private readonly StringSanitization Sanitizar;

        public Município(string nome, UF uf, StringValidation validar, StringSanitization sanitizar)
        {
            UF = uf ?? throw new ArgumentNullException(nameof(uf));

            Validar = validar ?? throw new ArgumentNullException(nameof(validar));
            Sanitizar = sanitizar ?? throw new ArgumentNullException(nameof(sanitizar));

            string sanitizedNome = Sanitizar.SanitizeData(data: nome);

            if (!Validar.ValidateData(data: sanitizedNome))
            {
                throw new ArgumentException($"Argumento 'nome'='{nome}' inválido!");
            }

            Nome = sanitizedNome;
        }
        private string FormatarMunicípioParaPIV()
        {
            return $"{UF.ObterSigla()} - {Nome}";
        }

        public string ObterMunicípioParaPIV()
        {
            return FormatarMunicípioParaPIV();
        }

        public string ObterPaísParaPIVMercosul()
        {
            return UF.ObterPaís();
        }
        public string ObterSiglaPaísParaPIVMercosul()
        {
            return UF.ObterSiglaPaís();
        }
        public string ObterCorPaísParaPIVMercosul()
        {
            return UF.ObterCorPaís();
        }

    }
}
