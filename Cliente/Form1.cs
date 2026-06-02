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
// Bibliografía:
//
// * [1] A. Gupta, “How to Use GitHub in Visual Studio 2022,” C# Corner. [En línea]. Disponible
// en: https://www.c-sharpcorner.com/article/how-to-use-github-in-visual-studio-2022/ [Accedido: 01-jun-2026].
// * [2] Microsoft, “Introduction to GitHub,” Microsoft Learn. [En línea]. Disponible
// en: https://learn.microsoft.com/en-us/training/modules/introduction-to-github/ [Accedido: 01-jun-2026].
// * [3] Microsoft, “Clonar un repositorio Git en Visual Studio,” Microsoft Learn. [En línea].
// Disponible en: https://learn.microsoft.com/es-es/visualstudio/version-control/git-clone-repository
// ?view=vs-2022 [Accedido: 01-jun-2026].
//
// ************************************************************************
using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using Protocolo;

namespace Cliente
{
    /// <summary>
    /// Formulario principal de la aplicación cliente.
    /// Permite realizar la autenticación del usuario y consultar
    /// la información de restricción vehicular.
    /// </summary>
    public partial class FrmValidador : Form
    {
        // Cliente TCP utilizado para conectarse al servidor
        private TcpClient remoto;

        // Flujo de comunicación entre cliente y servidor
        private NetworkStream flujo;

        /// <summary>
        /// Constructor del formulario.
        /// Inicializa los componentes gráficos.
        /// </summary>
        public FrmValidador()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento ejecutado al cargar el formulario.
        /// Establece la conexión inicial con el servidor.
        /// </summary>
        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                // Conecta con el servidor local en el puerto 8080
                remoto = new TcpClient("127.0.0.1", 8080);

                // Obtiene el flujo de comunicación
                flujo = remoto.GetStream();
            }
            catch (SocketException ex)
            {
                MessageBox.Show(
                    "No se puedo establecer conexión " + ex.Message,
                    "ERROR"
                );
            }

            // Deshabilita los controles hasta que el usuario inicie sesión
            panPlaca.Enabled = false;

            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkDomingo.Enabled = false;
            chkSabado.Enabled = false;
        }

        /// <summary>
        /// Evento del botón Iniciar.
        /// Envía las credenciales al servidor para validación.
        /// </summary>
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;

            // Verifica que los campos no estén vacíos
            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show(
                    "Se requiere el ingreso de usuario y contraseña",
                    "ADVERTENCIA"
                );

                return;
            }

            // Construye el pedido de autenticación
            Pedido pedido = new Pedido
            {
                Comando = "INGRESO",
                Parametros = new[] { usuario, contraseña }
            };

            // Envía el pedido al servidor
            Respuesta respuesta = HazOperacion(pedido);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            // Verifica si el acceso fue concedido
            if (respuesta.Estado == "OK" &&
                respuesta.Mensaje == "ACCESO_CONCEDIDO")
            {
                panPlaca.Enabled = true;
                panLogin.Enabled = false;

                MessageBox.Show(
                    "Acceso concedido",
                    "INFORMACIÓN"
                );

                txtModelo.Focus();
            }
            else if (respuesta.Estado == "NOK" &&
                     respuesta.Mensaje == "ACCESO_NEGADO")
            {
                panPlaca.Enabled = false;
                panLogin.Enabled = true;

                MessageBox.Show(
                    "No se pudo ingresar, revise credenciales",
                    "ERROR"
                );

                txtUsuario.Focus();
            }
        }

        /// <summary>
        /// Envía un pedido al servidor utilizando la clase Protocolo.
        /// </summary>
        /// <param name="pedido">Pedido a transmitir.</param>
        /// <returns>Respuesta recibida desde el servidor.</returns>
        private Respuesta HazOperacion(Pedido pedido)
        {
            try
            {
                return Protocolo.Protocolo.HazOperacion(
                    pedido,
                    flujo
                );
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "ERROR");
                return null;
            }
            catch (SocketException ex)
            {
                MessageBox.Show(
                    "Error al intentar transmitir " + ex.Message,
                    "ERROR"
                );

                return null;
            }
        }

        /// <summary>
        /// Evento del botón Consultar.
        /// Solicita al servidor el día de restricción de una placa.
        /// </summary>
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text;
            string marca = txtMarca.Text;
            string placa = txtPlaca.Text;

            // Construye el pedido de consulta
            Pedido pedido = new Pedido
            {
                Comando = "CALCULO",
                Parametros = new[] { modelo, marca, placa }
            };

            Respuesta respuesta = HazOperacion(pedido);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show(
                    "Error en la solicitud.",
                    "ERROR"
                );

                chkLunes.Checked = false;
                chkMartes.Checked = false;
                chkMiercoles.Checked = false;
                chkJueves.Checked = false;
                chkViernes.Checked = false;
            }
            else
            {
                // Procesa la respuesta recibida
                var partes = respuesta.Mensaje.Split(' ');

                MessageBox.Show(
                    "Se recibió: " + respuesta.Mensaje,
                    "INFORMACIÓN"
                );

                byte resultado = Byte.Parse(partes[1]);

                // Marca el día correspondiente según el indicador recibido
                switch (resultado)
                {
                    case 0b00000001:
                        chkLunes.Checked = true;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00010000:
                        chkMartes.Checked = true;
                        chkLunes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00001000:
                        chkMiercoles.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00000100:
                        chkJueves.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00000010:
                        chkViernes.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        break;

                    default:
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;
                }
            }
        }

        /// <summary>
        /// Evento del botón Número de Consultas.
        /// Solicita al servidor el contador de consultas realizadas.
        /// </summary>
        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            string mensaje = "hola";

            // Construye el pedido de contador
            Pedido pedido = new Pedido
            {
                Comando = "CONTADOR",
                Parametros = new[] { mensaje }
            };

            Respuesta respuesta = HazOperacion(pedido);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show(
                    "Error en la solicitud.",
                    "ERROR"
                );
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');

                MessageBox.Show(
                    "El número de pedidos recibidos en este cliente es "
                    + partes[0],
                    "INFORMACIÓN"
                );
            }
        }

        /// <summary>
        /// Evento ejecutado al cerrar el formulario.
        /// Libera los recursos de red utilizados.
        /// </summary>
        private void FrmValidador_FormClosing(
            object sender,
            FormClosingEventArgs e
        )
        {
            if (flujo != null)
            {
                flujo.Close();
            }

            if (remoto != null && remoto.Connected)
            {
                remoto.Close();
            }
        }
    }
}