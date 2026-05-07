using System.Text.RegularExpressions;

namespace Backend_PuntoVenta.Utils
{
    public class Validator
    {
        public static void ValidarNumero(int n, string campo)
        {
            if (n <= 0)
                throw new Exception($"{campo} debe ser mayor a 0");
        }

        public static void ValidarTexto(string texto, string campo)
        {
            // Permite vacío en busquedas
            if (string.IsNullOrWhiteSpace(texto))
                return;

            // Solo letras y num (sin espacios ni símbolos)
            if (!Regex.IsMatch(texto, @"^[a-zA-Z0-9]+$"))
                throw new Exception($"{campo} solo permite letras y números");
        }
    }
}