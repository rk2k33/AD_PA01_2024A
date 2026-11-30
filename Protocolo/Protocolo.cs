using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{

    public class Pedido
    {
        public string Comando { get; set; }
        public string[] Parametros { get; set; }

        // Separa el texto recibido en comando y parámetros
        public static Pedido Procesar(string mensaje)
        {
            var partes = mensaje.Split(' ');
            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        // Convierte el pedido a una cadena lista para enviarse por red
        public override string ToString()
        {
            return Comando + " " + string.Join(" ", Parametros);
        }
    }


    public class Respuesta
    {
        public string Estado { get; set; }
        public string Mensaje { get; set; }

        // Convierte la respuesta a texto con su estado y mensaje
        public override string ToString()
        {
            return Estado + " " + Mensaje;
        }
    }


    public class Protocolo
    {
        // Guarda el número de consultas válidas hechas por cada cliente
        private static Dictionary<string, int> listadoClientes = new Dictionary<string, int>();
        private static readonly object bloqueo = new object();
        private static Random aleatorio = new Random();

        // Envía un pedido al servidor por el flujo de red y devuelve el estado y mensaje de la respuesta
        public string[] HazOperacion(NetworkStream flujo, string comando, string[] parametros)
        {
            if (flujo == null)
            {
                return null;
            }

            try
            {
                // Se construye el pedido con el comando y sus parámetros
                Pedido pedido = new Pedido();
                pedido.Comando = comando;
                pedido.Parametros = parametros;

                // Se envía el pedido en bytes al servidor
                byte[] bufferTx = Encoding.UTF8.GetBytes(pedido.ToString());
                flujo.Write(bufferTx, 0, bufferTx.Length);

                // Se lee la respuesta que devuelve el servidor
                byte[] bufferRx = new byte[1024];
                int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);

                if (bytesRx == 0)
                {
                    return null;
                }

                string mensaje = Encoding.UTF8.GetString(bufferRx, 0, bytesRx);
                string[] partes = mensaje.Split(' ');

                // Se crea la respuesta con el estado y el texto restante
                Respuesta respuesta = new Respuesta();
                respuesta.Estado = partes[0];
                respuesta.Mensaje = string.Join(" ", partes.Skip(1).ToArray());

                return new string[] { respuesta.Estado, respuesta.Mensaje };
            }
            catch (SocketException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        // Procesa el mensaje recibido por el servidor y devuelve la respuesta en formato de texto
        public string ResolverPedido(string mensajeRx, string direccionCliente)
        {
            Pedido pedido = Pedido.Procesar(mensajeRx);

            Respuesta respuesta = new Respuesta();
            respuesta.Estado = "NOK";
            respuesta.Mensaje = "Comando no reconocido";

            switch (pedido.Comando)
            {
                case "INGRESO":
                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        if (aleatorio.Next(2) == 0)
                        {
                            respuesta.Estado = "OK";
                            respuesta.Mensaje = "ACCESO_CONCEDIDO";
                        }
                        else
                        {
                            respuesta.Estado = "NOK";
                            respuesta.Mensaje = "ACCESO_NEGADO";
                        }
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

                        if (ValidarPlaca(placa))
                        {
                            byte indicadorDia = ObtenerIndicadorDia(placa);
                            respuesta.Estado = "OK";
                            respuesta.Mensaje = placa + " " + indicadorDia;
                            ContadorCliente(direccionCliente);
                        }
                        else
                        {
                            respuesta.Mensaje = "Placa no válida";
                        }
                    }
                    break;

                case "CONTADOR":
                    lock (bloqueo)
                    {
                        if (listadoClientes.ContainsKey(direccionCliente))
                        {
                            respuesta.Estado = "OK";
                            respuesta.Mensaje = listadoClientes[direccionCliente].ToString();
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

        // Comprueba que la placa tenga tres letras mayúsculas y cuatro dígitos
        private bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, @"^[A-Z]{3}[0-9]{4}$");
        }

        // Devuelve el indicador binario del día de restricción según el último dígito de la placa
        private byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito = int.Parse(placa.Substring(6, 1));
            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return 0b00100000; // Lunes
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

        // Suma una consulta válida al contador del cliente indicado
        private void ContadorCliente(string direccionCliente)
        {
            lock (bloqueo)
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
