/*********************************************************************************************************
 * Práctica 07
 * Nombre: Miguel Bastidas
 * Fecha de realización: 20/11/2026
 * Fecha de entrega: 30/11/2026
 * Resultados:
 * Se clonó el repositorio que correspondía a la correción de la Prueba 1, y se le agregó el proyecto Protocolo
 * añadiendo la clase Protocolo, usando las clases Pedido y Respuesta.
 * Los métodos HazOperacion y ResolverPedido fueron pasados a la clase Protocolo, logrando que tanto
 * el cliente como el servidor dependan únicamente de esta clase y ya no manejen Pedido ni Respuesta de
 * forma directa. También se corrigió el error del puerto mostrado en la consola del servidor, el manejo
 * de desconexiones del cliente y el cierre de la conexión en el cliente, comprobando el
 * funcionamiento correcto del inicio de sesión, la consulta de placas y el contador de solicitudes.
 * 
 * Conclusiones:
 * 1. Es mejor tener, dentro de una sola clase como Protocolo, los métodos HazOperación y ResolverPedido,
 *    de esta forma, el cliente y servidor pueden comunicarse directamente con los pedidos y respuestas.
 *    
 * 2. Visual Studio tiene una buena integración con Github, pues se pueden clonar directorios directamente, 
 *    hacer commits, ver historiales de cambios, etc.
 * 
 * Recomendaciones:
 * 1. Siempre verificar que los puertos que se dicen en consola y los configurados en código sean los mismos,
 *    porque de no ser así, se pueden generar errores que no se podrían ver a simple vista.
 *    
 * 2. Es preferible realizar varios commits pequeños, envés de uno solo que cambie todo el código, pues se 
 *    tiene más trazabilidad de cada uno.
 *********************************************************************************************************/




using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Net;
using System.Net.Sockets;

namespace Servidor
{

    class Servidor
    {
        private static TcpListener escuchador;
        private static Protocolo.Protocolo protocolo = new Protocolo.Protocolo();

        static void Main(string[] args)
        {
            try
            {
                // Se inicia el servidor escuchando en el puerto 8080
                escuchador = new TcpListener(IPAddress.Any, 8080);
                escuchador.Start();
                Console.WriteLine("Servidor inició en el puerto 8080...");

                while (true)
                {
                    TcpClient cliente = escuchador.AcceptTcpClient();
                    Console.WriteLine("Cliente conectado, puerto: {0}", cliente.Client.RemoteEndPoint.ToString());
                    Thread hiloCliente = new Thread(ManipuladorCliente);
                    hiloCliente.Start(cliente);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al iniciar el servidor: " +
                    ex.Message);
            }
            finally
            {
                if (escuchador != null)
                {
                    escuchador.Stop();
                }
            }
        }

        // Recibe mensajes de un cliente conectado y envía la respuesta generada por el protocolo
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
                    Console.WriteLine("Se recibió: " + mensajeRx);

                    string direccionCliente = cliente.Client.RemoteEndPoint.ToString();
                    string respuesta = protocolo.ResolverPedido(mensajeRx, direccionCliente);
                    Console.WriteLine("Se envió: " + respuesta);

                    bufferTx = Encoding.UTF8.GetBytes(respuesta);
                    flujo.Write(bufferTx, 0, bufferTx.Length);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al manejar el cliente: " + ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error de conexión con el cliente: " + ex.Message);
            }
            finally
            {
                if (flujo != null)
                {
                    flujo.Close();
                }
                if (cliente != null)
                {
                    cliente.Close();
                }
            }
        }
    }
}
