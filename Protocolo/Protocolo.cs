using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{
    // Representa la estructura de una solicitud enviada por el cliente hacia el servidor
    public class Pedido
    {
        public string Comando { get; set; }
        public string[] Parametros { get; set; }

        // Descompone una cadena de texto recibida en su comando principal y sus parámetros
        public static Pedido Procesar(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return new Pedido
                {
                    Comando = string.Empty,
                    Parametros = new string[0]
                };
            }

            string[] partes = mensaje.Trim().Split(' ');
            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        public override string ToString()
        {
            if (Parametros == null || Parametros.Length == 0)
            {
                return Comando;
            }

            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    // Representa la respuesta generada por el servidor tras procesar un pedido
    public class Respuesta
    {
        public string Estado { get; set; }
        public string Mensaje { get; set; }

        // Convierte el texto recibido desde el servidor en un objeto Respuesta con estado y detalle
        public static Respuesta Procesar(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return new Respuesta
                {
                    Estado = Protocolo.ESTADO_NOK,
                    Mensaje = "Respuesta vacía"
                };
            }

            string[] partes = mensaje.Trim().Split(' ');
            return new Respuesta
            {
                Estado = partes[0].ToUpper(),
                Mensaje = string.Join(" ", partes.Skip(1).ToArray())
            };
        }

        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    // Centraliza la comunicación y las reglas del protocolo para que Cliente y Servidor no dependan de Pedido ni Respuesta
    public class Protocolo
    {
        public const int PUERTO_RED = 5000;
        public const int TAMANO_BUFFER = 1024;

        public const string ESTADO_OK = "OK";
        public const string ESTADO_NOK = "NOK";

        public const string COMANDO_INGRESO = "INGRESO";
        public const string COMANDO_CALCULO = "CALCULO";
        public const string COMANDO_CONTADOR = "CONTADOR";

        public const string ACCESO_CONCEDIDO = "ACCESO_CONCEDIDO";
        public const string ACCESO_NEGADO = "ACCESO_NEGADO";

        public const byte INDICADOR_LUNES = 0b00100000;
        public const byte INDICADOR_MARTES = 0b00010000;
        public const byte INDICADOR_MIERCOLES = 0b00001000;
        public const byte INDICADOR_JUEVES = 0b00000100;
        public const byte INDICADOR_VIERNES = 0b00000010;
        public const byte SIN_RESTRICCION = 0;

        private const string USUARIO_VALIDO = "root";
        private const string CLAVE_VALIDA = "admin20";
        private const string PATRON_PLACA = @"^[A-Z]{3}[0-9]{4}$";
        private const int CANTIDAD_PARAMETROS_INGRESO = 2;
        private const int CANTIDAD_PARAMETROS_CALCULO = 3;
        private const int INDICE_ULTIMO_DIGITO = 6;
        private const int RANGO_DECISION_ALEATORIA = 2;

        private readonly Dictionary<string, int> listadoClientes = new Dictionary<string, int>();
        private readonly Random generadorAleatorio = new Random();
        private readonly object bloqueoDatos = new object();

        public string EstadoRespuesta { get; private set; }
        public string MensajeRespuesta { get; private set; }

        // Arma el pedido, lo transmite al servidor por el flujo TCP y deja lista la respuesta recibida
        public bool HazOperacion(NetworkStream flujoRed, string comando, string[] parametros = null)
        {
            // Verifica que el flujo de red exista y esté habilitado para lectura y escritura antes de transmitir
            if (flujoRed == null || !flujoRed.CanWrite || !flujoRed.CanRead)
            {
                EstadoRespuesta = ESTADO_NOK;
                MensajeRespuesta = "No hay una conexión activa con el servidor.";
                return false;
            }

            try
            {
                Pedido pedido = new Pedido
                {
                    Comando = comando,
                    // Si no se reciben parámetros (null), inicializa un arreglo vacío para evitar errores de referencia nula
                    Parametros = parametros ?? new string[0]
                };

                byte[] bufferTransmision = Encoding.UTF8.GetBytes(pedido.ToString());
                flujoRed.Write(bufferTransmision, 0, bufferTransmision.Length);

                byte[] bufferRecepcion = new byte[TAMANO_BUFFER];
                int bytesRecibidos = flujoRed.Read(bufferRecepcion, 0, bufferRecepcion.Length);

                if (bytesRecibidos <= 0)
                {
                    EstadoRespuesta = ESTADO_NOK;
                    MensajeRespuesta = "El servidor cerró la conexión.";
                    return false;
                }

                string mensajeRecibido = Encoding.UTF8.GetString(bufferRecepcion, 0, bytesRecibidos);
                Respuesta respuesta = Respuesta.Procesar(mensajeRecibido);

                EstadoRespuesta = respuesta.Estado;
                MensajeRespuesta = respuesta.Mensaje;
                return true;
            }
            catch (IOException ex)
            {
                EstadoRespuesta = ESTADO_NOK;
                MensajeRespuesta = "Error de lectura o escritura en la red: " + ex.Message;
                return false;
            }
            catch (SocketException ex)
            {
                EstadoRespuesta = ESTADO_NOK;
                MensajeRespuesta = "Error de socket al transmitir: " + ex.Message;
                return false;
            }
            catch (ObjectDisposedException)
            {
                EstadoRespuesta = ESTADO_NOK;
                MensajeRespuesta = "La conexión ya fue cerrada.";
                return false;
            }
        }

        // Interpreta el mensaje del cliente, ejecuta la operación solicitada y devuelve la respuesta formateada
        public string ResolverPedido(string mensajeRecibido, string direccionCliente)
        {
            Pedido pedido = Pedido.Procesar(mensajeRecibido);

            Respuesta respuesta = new Respuesta
            {
                Estado = ESTADO_NOK,
                Mensaje = "Comando no reconocido"
            };

            switch (pedido.Comando)
            {
                case COMANDO_INGRESO:
                    if (pedido.Parametros.Length == CANTIDAD_PARAMETROS_INGRESO &&
                        pedido.Parametros[0] == USUARIO_VALIDO &&
                        pedido.Parametros[1] == CLAVE_VALIDA)
                    {
                        bool accesoAprobado;
                        lock (bloqueoDatos)
                        {
                            accesoAprobado = generadorAleatorio.Next(RANGO_DECISION_ALEATORIA) == 0;
                        }

                        if (accesoAprobado)
                        {
                            respuesta = new Respuesta
                            {
                                Estado = ESTADO_OK,
                                Mensaje = ACCESO_CONCEDIDO
                            };
                        }
                        else
                        {
                            respuesta = new Respuesta
                            {
                                Estado = ESTADO_NOK,
                                Mensaje = ACCESO_NEGADO
                            };
                        }
                    }
                    else
                    {
                        respuesta.Mensaje = ACCESO_NEGADO;
                    }
                    break;

                case COMANDO_CALCULO:
                    if (pedido.Parametros.Length == CANTIDAD_PARAMETROS_CALCULO)
                    {
                        string placa = pedido.Parametros[2].ToUpper();

                        if (ValidarPlaca(placa))
                        {
                            byte indicadorDia = ObtenerIndicadorDia(placa);
                            respuesta = new Respuesta
                            {
                                Estado = ESTADO_OK,
                                Mensaje = $"{placa} {indicadorDia}"
                            };
                            IncrementarContadorCliente(direccionCliente);
                        }
                        else
                        {
                            respuesta.Mensaje = "Placa no válida";
                        }
                    }
                    else
                    {
                        respuesta.Mensaje = "Datos del vehículo incompletos";
                    }
                    break;

                case COMANDO_CONTADOR:
                    lock (bloqueoDatos)
                    {
                        if (listadoClientes.ContainsKey(direccionCliente))
                        {
                            respuesta = new Respuesta
                            {
                                Estado = ESTADO_OK,
                                Mensaje = listadoClientes[direccionCliente].ToString()
                            };
                        }
                        else
                        {
                            respuesta.Mensaje = "No hay solicitudes previas";
                        }
                    }
                    break;
            }

            return respuesta.ToString();
        }

        // Comprueba que la placa tenga exactamente tres letras seguidas de cuatro dígitos
        private bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, PATRON_PLACA);
        }

        // Obtiene el bit correspondiente al día de restricción vehicular según el último dígito de la placa
        private byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito = int.Parse(placa.Substring(INDICE_ULTIMO_DIGITO, 1));

            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return INDICADOR_LUNES;

                case 3:
                case 4:
                    return INDICADOR_MARTES;

                case 5:
                case 6:
                    return INDICADOR_MIERCOLES;

                case 7:
                case 8:
                    return INDICADOR_JUEVES;

                case 9:
                case 0:
                    return INDICADOR_VIERNES;

                default:
                    return SIN_RESTRICCION;
            }
        }

        // Registra de forma segura cuántas consultas válidas de placa ha realizado cada cliente
        private void IncrementarContadorCliente(string direccionCliente)
        {
            lock (bloqueoDatos)
            {
                if (listadoClientes.ContainsKey(direccionCliente))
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
}
