using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Protocolo
{
    public class Respuesta
    {
        /// <summary>Estado de la respuesta ("OK" o "NOK").</summary>
        public string Estado { get; set; }

        ///Mensaje adicional (puede incluir datos separados por espacios).
        public string Mensaje { get; set; }

        public Respuesta()
        {
            Estado = "NOK";
            Mensaje = string.Empty;
        }

        public Respuesta(string estado, string mensaje)
        {
            Estado = estado ?? "NOK";
            Mensaje = mensaje ?? string.Empty;
        }
    }
}
