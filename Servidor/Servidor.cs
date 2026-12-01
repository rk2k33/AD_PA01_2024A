// ************************************************************************
// Práctica 07
// Eliseo Quintana
// Fecha de realizacion: 29/11/2026
// Fecha de entrega: 30/12/2026
// Resultados:
// * Se implementó la clase Protocolo con los métodos HazOperacion y
//   ResolverPedido para que el cliente y el servidor trabajen únicamente
//   con dicha clase sin depender de Pedido ni Respuesta.
// * Se corrigieron los errores de manejo de conexiones y puerto en el
//   servidor y el cierre prematuro del flujo de red en el cliente,
//   logrando validar credenciales, placas y el contador de consultas.
// Conclusiones:
// * Encapsular las reglas de comunicación dentro del proyecto Protocolo
//   reduce el acoplamiento entre capas y hace que el código del cliente
//   y del servidor sea mucho más limpio y fácil de mantener.
// * Integrar Git y GitHub directamente en Visual Studio 2022 agiliza el
//   control de versiones y permite respaldar de forma ordenada cada
//   mejora realizada sobre un proyecto existente.
// Recomendaciones:
// * Controlar tanto SocketException como IOException en los hilos de
//   atención del servidor para evitar que la desconexión repentina de un
//   cliente detenga toda la aplicación.
// * Realizar commits descriptivos por cada cambio importante y verificar
//   que el repositorio remoto sea público antes de compartir su enlace.
// ************************************************************************

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Servidor
{
    public class Servidor
    {
        private static TcpListener escuchador;
        private static readonly Protocolo.Protocolo protocolo = new Protocolo.Protocolo();

        static void Main(string[] args)
        {
            try
            {
                // Se inicia la escucha de conexiones entrantes en el puerto definido por el protocolo
                escuchador = new TcpListener(IPAddress.Any, Protocolo.Protocolo.PUERTO_RED);
                escuchador.Start();
                Console.WriteLine($"Servidor iniciado en el puerto {Protocolo.Protocolo.PUERTO_RED}...");

                // Por cada cliente que se conecta se crea un hilo independiente para atender sus solicitudes
                while (true)
                {
                    TcpClient cliente = escuchador.AcceptTcpClient();
                    string direccionRemota = cliente.Client.RemoteEndPoint.ToString();
                    Console.WriteLine("Cliente conectado desde: {0}", direccionRemota);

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
                // Se detiene el escuchador únicamente si llegó a inicializarse, lo cual evita errores por
                // referencia nula gracias al operador condicional nulo (?.)
                escuchador?.Stop();
            }
        }

        // Atiende en bucle los mensajes de un cliente y delega la resolución al objeto Protocolo
        private static void ManipuladorCliente(object parametroCliente)
        {
            TcpClient cliente = (TcpClient)parametroCliente;
            NetworkStream flujoRed = null;
            string direccionCliente = "desconocido";

            try
            {
                direccionCliente = cliente.Client.RemoteEndPoint.ToString();
                flujoRed = cliente.GetStream();

                byte[] bufferTransmision;
                byte[] bufferRecepcion = new byte[Protocolo.Protocolo.TAMANO_BUFFER];
                int bytesRecibidos;

                while ((bytesRecibidos = flujoRed.Read(bufferRecepcion, 0, bufferRecepcion.Length)) > 0)
                {
                    string mensajeRecibido = Encoding.UTF8.GetString(bufferRecepcion, 0, bytesRecibidos);
                    Console.WriteLine("Se recibió: " + mensajeRecibido);

                    string mensajeRespuesta = protocolo.ResolverPedido(mensajeRecibido, direccionCliente);
                    Console.WriteLine("Se envió: " + mensajeRespuesta);

                    bufferTransmision = Encoding.UTF8.GetBytes(mensajeRespuesta);
                    flujoRed.Write(bufferTransmision, 0, bufferTransmision.Length);
                }

                Console.WriteLine("Cliente desconectado: " + direccionCliente);
            }
            catch (IOException)
            {
                // Ocurre cuando el cliente cierra la ventana o se interrumpe la red mientras se esperaba lectura
                Console.WriteLine("El cliente " + direccionCliente + " cerró la conexión repentinamente.");
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Error de socket al manejar el cliente " + direccionCliente + ": " + ex.Message);
            }
            finally
            {
                // Se libera el flujo y el socket del cliente al terminar, verificando primero que no sean nulos
                flujoRed?.Close();
                cliente?.Close();
            }
        }
    }
}
