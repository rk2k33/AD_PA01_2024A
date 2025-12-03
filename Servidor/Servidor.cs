using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using Protocolo;

namespace Servidor
{
    class Servidor
    {
        private static TcpListener escuchador;
        private static Dictionary<string, int> listadoClientes = new Dictionary<string, int>();

        static void Main(string[] args)
        {
            try
            {
                escuchador = new TcpListener(IPAddress.Any, 8080);
                escuchador.Start();
                Console.WriteLine("Servidor inició en el puerto 8080..."); // CORREGIDO: coincidencia con el puerto real

                while (true)
                {
                    TcpClient cliente = escuchador.AcceptTcpClient();
                    Console.WriteLine("Cliente conectado, endpoint: {0}", cliente.Client.RemoteEndPoint.ToString());
                    Thread hiloCliente = new Thread(ManipuladorCliente);
                    hiloCliente.Start(cliente);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al iniciar el servidor: " + ex.Message);
            }
            finally
            {
                escuchador?.Stop();
            }
        }

        private static void ManipuladorCliente(object obj)
        {
            TcpClient cliente = (TcpClient)obj;
            NetworkStream flujo = null;
            try
            {
                flujo = cliente.GetStream();
                byte[] bufferTx;
                byte[] bufferRx = new byte[1024];
                int bytesRx;

                while ((bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length)) > 0)
                {
                    string mensajeRx = Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

                    // Nota: ahora usamos Protocolo para parsear el pedido
                    Pedido pedido = Protocolo.Protocolo.ProcesarPedido(mensajeRx);
                    Console.WriteLine("Se recibió: " + mensajeRx);

                    string direccionCliente = cliente.Client.RemoteEndPoint.ToString();

                    // Llamamos a Protocolo.ResolverPedido pasando funciones auxiliares
                    Respuesta respuesta = Protocolo.Protocolo.ResolverPedido(
                        pedido,
                        direccionCliente,
                        obtenerIndicadorDiaFunc: ObtenerIndicadorDia,
                        contadorClienteAction: ContadorClienteFromServer);

                    // Caso especial: si el comando es CONTADOR, responder con el número tomando diccionario
                    if (pedido != null && pedido.Comando == "CONTADOR")
                    {
                        if (listadoClientes.ContainsKey(direccionCliente))
                        {
                            respuesta = new Respuesta { Estado = "OK", Mensaje = listadoClientes[direccionCliente].ToString() };
                        }
                        else
                        {
                            respuesta = new Respuesta { Estado = "NOK", Mensaje = "No hay solicitudes previas" };
                        }
                    }

                    Console.WriteLine("Se envió: " + respuesta.Estado + " " + respuesta.Mensaje);

                    bufferTx = Encoding.UTF8.GetBytes(respuesta.Estado + " " + respuesta.Mensaje);
                    flujo.Write(bufferTx, 0, bufferTx.Length);
                }

            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al manejar el cliente: " + ex.Message);
            }
            finally
            {
                flujo?.Close();
                cliente?.Close();
            }
        }

        // Delegado compatible con Protocolo.ResolverPedido: recibe placa y devuelve byte indicador
        private static byte ObtenerIndicadorDia(string placa)
        {
            // extrae el penúltimo carácter original: la posición 6 (0-based) en formato AAA9999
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

        private static void ContadorClienteFromServer(string direccionCliente)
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
