// *************************************************************** 
// Práctica 07
// Mariano Zambrano
// Fecha de realizacion: 26/11/2025 
// Fecha de entrega: 03/12/2025 
// Resultados: 

// Conclusiones: 
//  *  Las características de C# como properties, métodos de extensión y LINQ facilitan la implementación de protocolos de comunicación.
//  * Centralizar la lógica de procesamiento en la clase Protocolo redujo la duplicación de código entre cliente y servidor.
//  * La separación de responsabilidades en clases (Pedido, Respuesta, Protocolo) mejora la mantenibilidad del código.
//  * GitHub es una herramienta fundamental para el control de versiones y colaboración en proyectos de software.
// Recomendaciones: 
//  * Agregar logging más detallado para facilitar la depuración.
//  * Implementar patrones de diseño como Factory para la creación de comandos.
//  * Utilizar branches para desarrollar nuevas características.
//  * Considerar el uso de interfaces para desacoplar componentes.
// ****************************************************************


using System;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Protocolo
{
    public class Protocolo
    {

        /// Construye el mensaje a enviar a partir de comando y parámetros.
        /// Formato simple: "<COMANDO> param1 param2 ..."
        public static string ConstruirMensaje(string comando, string[] parametros)
        {
            if (parametros == null || parametros.Length == 0)
                return comando;
            return comando + " " + string.Join(" ", parametros);
        }
        /// Parsea la respuesta textual del servidor a un objeto Respuesta.
        /// Formato esperado: "ESTADO MENSAJE..."

        public static Respuesta ParsearRespuesta(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                return new Respuesta { Estado = "NOK", Mensaje = "Respuesta vacía" };

            var partes = mensaje.Split(' ');
            var estado = partes[0];
            var resto = partes.Length > 1 ? string.Join(" ", partes.Skip(1)) : string.Empty;

            return new Respuesta
            {
                Estado = estado,
                Mensaje = resto
            };
        }


        /// HazOperacion: método para el cliente. Envía el pedido por el flujo y espera la respuesta.
        /// Usa UTF8, buffer 1024 bytes (igual que antes).
        /// Nota: NO cierra el flujo ni el cliente. Eso lo deben manejar las capas superiores (form).

        public static Respuesta HazOperacion(NetworkStream flujo, string comando, string[] parametros)
        {
            if (flujo == null || !flujo.CanWrite || !flujo.CanRead)
                throw new ArgumentException("NetworkStream no válido o no disponible.");

            try
            {
                string mensajeTx = ConstruirMensaje(comando, parametros);
                byte[] bufferTx = Encoding.UTF8.GetBytes(mensajeTx);
                flujo.Write(bufferTx, 0, bufferTx.Length);

                byte[] bufferRx = new byte[1024];
                int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);
                if (bytesRx <= 0)
                    return new Respuesta { Estado = "NOK", Mensaje = "No hay datos de respuesta" };

                string mensajeRx = Encoding.UTF8.GetString(bufferRx, 0, bytesRx);
                return ParsearRespuesta(mensajeRx);
            }
            catch (SocketException ex)
            {
                return new Respuesta { Estado = "NOK", Mensaje = "Socket error: " + ex.Message };
            }
            catch (Exception ex)
            {
                return new Respuesta { Estado = "NOK", Mensaje = "Error: " + ex.Message };
            }
        }

        /// Procesa (parsea) el texto recibido en el servidor y retorna un Pedido.
        /// Internamente delega a Pedido.Procesar si existe (se mantiene compatibilidad).

        public static Pedido ProcesarPedido(string mensaje)
        {
            return Pedido.Procesar(mensaje);
        }


        /// ResolverPedido: lógica central del servidor para interpretar un pedido y devolver respuesta.
        /// Mueve aquí la lógica que previamente estaba en la clase Servidor.

        public static Respuesta ResolverPedido(Pedido pedido, string direccionCliente, Func<string, byte> obtenerIndicadorDiaFunc, Action<string> contadorClienteAction)
        {
            // Comportamiento por defecto
            Respuesta respuesta = new Respuesta { Estado = "NOK", Mensaje = "Comando no reconocido" };

            if (pedido == null || string.IsNullOrEmpty(pedido.Comando))
                return respuesta;

            switch (pedido.Comando)
            {
                case "INGRESO":
                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        respuesta = new Random().Next(2) == 0
                            ? new Respuesta { Estado = "OK", Mensaje = "ACCESO_CONCEDIDO" }
                            : new Respuesta { Estado = "NOK", Mensaje = "ACCESO_NEGADO" };
                    }
                    else
                    {
                        respuesta.Mensaje = "ACCESO_NEGADO";
                    }
                    break;

                case "CALCULO":
                    if (pedido.Parametros.Length == 3)
                    {
                        string modelo = pedido.Parametros[0];
                        string marca = pedido.Parametros[1];
                        string placa = pedido.Parametros[2];
                        if (!string.IsNullOrEmpty(placa) && placa.Length >= 7)
                        {
                            if (ValidarPlacaInterna(placa))
                            {
                                byte indicadorDia = obtenerIndicadorDiaFunc(placa);
                                respuesta = new Respuesta { Estado = "OK", Mensaje = $"{placa} {indicadorDia}" };
                                contadorClienteAction?.Invoke(direccionCliente);
                            }
                            else
                            {
                                respuesta.Mensaje = "Placa no válida";
                            }
                        }
                        else
                        {
                            respuesta.Mensaje = "Placa no válida";
                        }
                    }
                    break;

                case "CONTADOR":
                    // CONTADOR será resuelto por la acción externa en el servidor (ej: una lambda que mira el diccionario)
                    respuesta = new Respuesta { Estado = "NOK", Mensaje = "No implementado" };
                    break;
            }

            return respuesta;
        }

        // Validación de placa reutilizable
        private static bool ValidarPlacaInterna(string placa)
        {
            // Misma expresión regular que antes (solo letras mayúsculas y 4 dígitos).
            return System.Text.RegularExpressions.Regex.IsMatch(placa, @"^[A-Z]{3}[0-9]{4}$");
        }
    }
}
