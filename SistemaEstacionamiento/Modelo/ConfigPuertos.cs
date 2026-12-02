using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SistemaEstacionamiento.Modelo
{
    /// <summary>
    /// Lee un archivo de configuración de puertos en formato clave=valor
    /// colocado en la misma carpeta del ejecutable.
    /// Ejemplo de archivo (puertos.cfg):
    ///   COM=COM4
    ///   COM_RELE=COM5
    /// - Se permiten comentarios con # o ; al inicio de la línea.
    /// - Se ignoran espacios en blanco alrededor de '='.
    /// </summary>
    public static class ConfigPuertos
    {
        public const string DefaultFileName = "puertos.cfg";

        private static Dictionary<string, string> _cache;

        /// <summary>
        /// Devuelve el valor de una clave en el archivo de configuración si existe, si no, retorna null.
        /// </summary>
        public static string Get(string key, string fileName = DefaultFileName)
        {
            try
            {
                EnsureLoaded(fileName);
                if (_cache != null && _cache.TryGetValue(key.Trim().ToUpperInvariant(), out var value))
                    return value;
            }
            catch { /* Ignorar y devolver null */ }
            return null;
        }

        /// <summary>
        /// Carga y cachea el archivo si aún no está cargado.
        /// </summary>
        private static void EnsureLoaded(string fileName)
        {
            if (_cache != null) return;

            var baseDir = AppDomain.CurrentDomain.BaseDirectory; // Carpeta del ejecutable
            var path = Path.Combine(baseDir, fileName);

            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!File.Exists(path))
            {
                _cache = dict;
                return;
            }

            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;
                if (line.StartsWith("#") || line.StartsWith(";")) continue;

                var idx = line.IndexOf('=');
                if (idx <= 0) continue;

                var k = line.Substring(0, idx).Trim();
                var v = line.Substring(idx + 1).Trim();
                if (!string.IsNullOrEmpty(k))
                {
                    dict[k.ToUpperInvariant()] = v; // último valor gana
                }
            }

            _cache = dict;
        }
    }
}
