using System;
using System.Collections.Generic;
using System.Globalization;

namespace formularios
{
    public static class Utilidades
    {
        public static List<double> ParseNumeros(string texto)
        {
            var resultado = new List<double>();
            if (string.IsNullOrWhiteSpace(texto)) return resultado;

            var separadores = new[] { ' ', ',', ';', '\r', '\n', '\t' };
            var partes = texto.Split(separadores, StringSplitOptions.RemoveEmptyEntries);
            foreach (var parte in partes)
            {
                if (double.TryParse(parte, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                {
                    resultado.Add(valor);
                }
            }
            return resultado;
        }
    }
}