using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace XmlIsValid_CORE.Utilities
{
    public class ValidationFunction
    {
        public static bool ValidDigitVerificator(string chave)
        {
            int[] pesos = { 2, 3, 4, 5, 6, 7, 8, 9 };
            int soma = 0;
            int pesoIndex = 0;

            for (int i = 42; i >= 0; i--)
            {
                soma += (chave[i] - '0') * pesos[pesoIndex];
                pesoIndex = (pesoIndex + 1) % pesos.Length;
            }

            int resto = soma % 11;
            int dvCalculado = resto < 2 ? 0 : 11 - resto;

            int dvInformado = chave[43] - '0';

            return dvCalculado == dvInformado;
        }
        public static bool KeyValidFormat(string chave)
        {
            var digits = Regex.Replace(chave, @"\D", "");
            return !string.IsNullOrWhiteSpace(chave)
                && digits.Length == 44
                && digits.All(char.IsDigit);
        }

    }
}
