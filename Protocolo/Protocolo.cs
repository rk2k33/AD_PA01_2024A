// ************************************************************************
// Practica 07
// Dylan Lopez
// Fecha de realización: 01/06/2026
// Fecha de entrega: 03/06/2026
//
// Resultados:
// * Se implementó correctamente la gestión de versiones del proyecto mediante GitHub y su integración
// con Visual Studio, permitiendo realizar el seguimiento de los cambios efectuados durante el desarrollo
// de la aplicación cliente-servidor. A través del uso de repositorios remotos, commits y sincronización
// del código, se logró mantener un historial organizado de las modificaciones realizadas, facilitando
// la administración y respaldo del proyecto durante toda la práctica.
// * Se realizaron diversas modificaciones en la estructura del sistema con el fin de mejorar la o
// rganización y reutilización del código. Entre los cambios más importantes se encuentra la creación de
// la clase Protocolo, la cual centraliza la lógica de comunicación entre el cliente y el servidor
// mediante los métodos HazOperacion() y ResolverPedido(). Además, se adaptó el código del cliente y del
// servidor para utilizar esta nueva clase en lugar de trabajar directamente con las clases Pedido y
// Respuesta, logrando una mejor separación de responsabilidades. También se corrigieron errores
// relacionados con la comunicación de red y el manejo de conexiones, verificando finalmente el correcto
// funcionamiento de los procesos de autenticación, validación de placas y consulta del contador de solicitudes.
//
// Conclusiones:
//
// * Mediante el uso de GitHub se logró gestionar adecuadamente las diferentes versiones del proyecto
// desarrollado en Visual Studio, permitiendo registrar los cambios realizados y mantener un historial
// organizado del desarrollo de la aplicación cliente-servidor.
// * La integración de GitHub con Visual Studio facilitó el trabajo sobre el proyecto, permitiendo
// almacenar el código de forma segura en un repositorio remoto y realizar modificaciones, correcciones
// y actualizaciones de manera controlada durante toda la práctica
//
// Recomendaciones:
//
// * Realizar commits frecuentes y con mensajes descriptivos para identificar fácilmente los cambios
// efectuados en cada etapa del desarrollo y facilitar el seguimiento de versiones del proyecto.
// * Verificar siempre la correcta configuración del repositorio remoto y sincronizar periódicamente
// los cambios con GitHub para evitar conflictos, pérdida de información o problemas al compartir el
// proyecto con otros desarrolladores.
//
// ************************************************************************
using System;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{
    // Representa una solicitud enviada desde el cliente al servidor.
    public class Pedido
    {
        // Comando que indica la operación a ejecutar.
        public string Comando { get; set; }

        // Parámetros asociados al comando.
        public string[] Parametros { get; set; }

        // Convierte un mensaje de texto recibido en un objeto Pedido.
        public static Pedido Procesar(string mensaje)
        {
            var partes = mensaje.Split(' ');

            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        // Convierte el pedido a una cadena de texto para transmisión.
        public override string ToString()
        {
            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    // Representa la respuesta enviada por el servidor al cliente.
    public class Respuesta
    {
        // Estado de la operación (OK o NOK).
        public string Estado { get; set; }

        // Mensaje asociado al resultado de la operación.
        public string Mensaje { get; set; }

        // Convierte el mensaje recibido desde la red en un objeto Respuesta.
        public static Respuesta Procesar(string mensaje)
        {
            var partes = mensaje.Split(new char[] { ' ' }, 2);

            return new Respuesta
            {
                Estado = partes[0],
                Mensaje = partes.Length > 1 ? partes[1] : ""
            };
        }

        // Convierte la respuesta a formato texto para transmisión.
        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    // Centraliza la comunicación entre cliente y servidor.
    public class Protocolo
    {
        // Envía una solicitud al servidor y recibe la respuesta.
        public static Respuesta HazOperacion(
            Pedido pedido,
            NetworkStream flujo)
        {
            // Verifica que exista una conexión activa.
            if (flujo == null)
            {
                throw new InvalidOperationException(
                    "No hay conexión"
                );
            }

            // Convierte el pedido a bytes para enviarlo por la red.
            byte[] bufferTx =
                Encoding.UTF8.GetBytes(pedido.ToString());

            flujo.Write(bufferTx, 0, bufferTx.Length);

            // Buffer utilizado para recibir la respuesta.
            byte[] bufferRx = new byte[1024];

            int bytesRx =
                flujo.Read(bufferRx, 0, bufferRx.Length);

            // Convierte los datos recibidos a texto.
            string mensaje =
                Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

            // Convierte el mensaje recibido en un objeto Respuesta.
            return Respuesta.Procesar(mensaje);
        }

        // Procesa los pedidos recibidos por el servidor.
        public static Respuesta ResolverPedido(
            Pedido pedido,
            string direccionCliente,
            System.Collections.Generic.Dictionary<string, int>
                listadoClientes)
        {
            // Respuesta por defecto cuando el comando no existe.
            Respuesta respuesta = new Respuesta
            {
                Estado = "NOK",
                Mensaje = "Comando no reconocido"
            };

            switch (pedido.Comando)
            {
                // Valida las credenciales del usuario.
                case "INGRESO":

                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        respuesta = new Random().Next(2) == 0
                            ? new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = "ACCESO_CONCEDIDO"
                            }
                            : new Respuesta
                            {
                                Estado = "NOK",
                                Mensaje = "ACCESO_NEGADO"
                            };
                    }
                    else
                    {
                        respuesta.Mensaje = "ACCESO_NEGADO";
                    }

                    break;

                // Calcula el día de restricción según la placa.
                case "CALCULO":

                    if (pedido.Parametros.Length == 3)
                    {
                        string placa = pedido.Parametros[2];

                        if (ValidarPlaca(placa))
                        {
                            byte indicadorDia =
                                ObtenerIndicadorDia(placa);

                            respuesta = new Respuesta
                            {
                                Estado = "OK",
                                Mensaje =
                                    $"{placa} {indicadorDia}"
                            };

                            // Incrementa el contador del cliente.
                            ContadorCliente(
                                direccionCliente,
                                listadoClientes
                            );
                        }
                        else
                        {
                            respuesta.Mensaje =
                                "Placa no válida";
                        }
                    }

                    break;

                // Retorna la cantidad de consultas realizadas.
                case "CONTADOR":

                    if (listadoClientes.ContainsKey(
                        direccionCliente))
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje =
                                listadoClientes[
                                    direccionCliente
                                ].ToString()
                        };
                    }
                    else
                    {
                        respuesta.Mensaje =
                            "No hay solicitudes previas";
                    }

                    break;
            }

            return respuesta;
        }

        // Verifica que la placa tenga el formato correcto.
        private static bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(
                placa,
                @"^[A-Z]{3}[0-9]{4}$"
            );
        }

        // Determina el día de restricción según el último dígito.
        private static byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito =
                int.Parse(placa.Substring(6, 1));

            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return 0b00000001; // Lunes

                case 3:
                case 4:
                    return 0b00010000; // Martes

                case 5:
                case 6:
                    return 0b00001000; // Miércoles

                case 7:
                case 8:
                    return 0b00000100; // Jueves

                case 9:
                case 0:
                    return 0b00000010; // Viernes

                default:
                    return 0;
            }
        }

        // Actualiza el número de consultas realizadas por un cliente.
        private static void ContadorCliente(
            string direccionCliente,
            System.Collections.Generic.Dictionary<string, int>
                listadoClientes)
        {
            if (listadoClientes.ContainsKey(
                direccionCliente))
            {
                listadoClientes[direccionCliente]++;
            }
            else
            {
                listadoClientes[direccionCliente] = 1;
            }
        }
    }
}
