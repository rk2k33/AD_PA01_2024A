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
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using Protocolo;

namespace Servidor
{
    // Clase principal encargada de iniciar el servidor y gestionar las conexiones de los clientes.
    class Servidor
    {
        // Escuchador TCP utilizado para aceptar conexiones entrantes.
        private static TcpListener escuchador;

        // Almacena la cantidad de consultas realizadas por cada cliente.
        private static Dictionary<string, int> listadoClientes
            = new Dictionary<string, int>();

        // Punto de entrada de la aplicación servidor.
        static void Main(string[] args)
        {
            try
            {
                // Inicializa el servidor en el puerto 8080.
                escuchador = new TcpListener(IPAddress.Any, 8080);
                escuchador.Start();

                Console.WriteLine("Servidor inició en el puerto 8080...");

                // Mantiene al servidor escuchando solicitudes de forma continua.
                while (true)
                {
                    // Espera la conexión de un cliente.
                    TcpClient cliente = escuchador.AcceptTcpClient();

                    Console.WriteLine(
                        "Cliente conectado: {0}",
                        cliente.Client.RemoteEndPoint
                    );

                    // Crea un hilo independiente para atender al cliente.
                    new Thread(ManipuladorCliente).Start(cliente);
                }
            }
            catch (SocketException ex)
            {
                // Muestra errores relacionados con la comunicación de red.
                Console.WriteLine("Error de socket: " + ex.Message);
            }
            finally
            {
                // Libera el puerto y detiene el servidor.
                escuchador?.Stop();
            }
        }

        // Atiende las solicitudes enviadas por un cliente conectado.
        private static void ManipuladorCliente(object obj)
        {
            TcpClient cliente = (TcpClient)obj;
            NetworkStream flujo = null;

            try
            {
                // Obtiene el flujo de comunicación asociado al cliente.
                flujo = cliente.GetStream();

                // Buffer utilizado para recibir datos desde la red.
                byte[] bufferRx = new byte[1024];
                int bytesRx;

                // Mantiene la comunicación mientras el cliente siga conectado.
                while ((bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length)) > 0)
                {
                    // Convierte los bytes recibidos a texto.
                    string mensajeRx =
                        Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

                    // Convierte el mensaje recibido en un objeto Pedido.
                    Pedido pedido = Pedido.Procesar(mensajeRx);

                    Console.WriteLine("Recibido: " + pedido);

                    // Obtiene la dirección del cliente para el control de consultas.
                    string dir =
                        cliente.Client.RemoteEndPoint.ToString();

                    // Procesa el pedido mediante la clase Protocolo.
                    Respuesta respuesta =
                        Protocolo.Protocolo.ResolverPedido(
                            pedido,
                            dir,
                            listadoClientes
                        );

                    Console.WriteLine("Enviado: " + respuesta);

                    // Convierte la respuesta a bytes para enviarla al cliente.
                    byte[] bufferTx = Encoding.UTF8.GetBytes(respuesta.ToString());

                    flujo.Write(bufferTx, 0, bufferTx.Length);
                }

            }
            catch (SocketException ex)
            {
                // Captura errores producidos durante la comunicación.
                Console.WriteLine(
                    "Error manejando cliente: " + ex.Message
                );
            }
            finally
            {
                // Cierra los recursos utilizados por la conexión.
                flujo?.Close();
                cliente?.Close();
            }
        }
    }
}