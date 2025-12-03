using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Protocolo
{
    public class Pedido
    {
        /// Comando del pedido (ej: "INGRESO", "CALCULO", "CONTADOR").
        public string Comando { get; set; }

        /// Parámetros del pedido en orden.
        public string[] Parametros { get; set; } = Array.Empty<string>();

        /// Constructor vacío necesario para serializadores.
        public Pedido() { }

        /// Constructor con comando y parámetros.
        public Pedido(string comando, params string[] parametros)
        {
            Comando = comando ?? throw new ArgumentNullException(nameof(comando));
            Parametros = parametros ?? Array.Empty<string>();
        }

        /// Parsea un mensaje de texto en un Pedido.
        /// - El primer token es COMANDO.
        /// - Los tokens siguientes son parámetros.
        /// Devuelve null si el mensaje está vacío o no contiene comando.

        public static Pedido Procesar(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                return null;

            // Normalizamos espacios y cortamos por espacios en blanco
            var tokens = mensaje.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
                return null;

            string comando = tokens[0].ToUpperInvariant();
            string[] parametros = tokens.Length > 1 ? tokens.Skip(1).ToArray() : Array.Empty<string>();

            return new Pedido(comando, parametros);
        }
    }
}
