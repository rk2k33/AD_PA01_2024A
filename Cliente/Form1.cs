using System;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Cliente
{
    public partial class FrmValidador : Form
    {
        private const string DIRECCION_SERVIDOR = "127.0.0.1";

        private TcpClient clienteRemoto;
        private NetworkStream flujoRed;
        private readonly Protocolo.Protocolo protocolo = new Protocolo.Protocolo();

        public FrmValidador()
        {
            InitializeComponent();
        }

        // Al abrir la ventana se establece la conexión inicial y se bloquea el panel de consultas hasta iniciar sesión
        private void FrmValidador_Load(object sender, EventArgs e)
        {
            ConectarServidor();

            pnlPlaca.Enabled = false;
            cbxLunes.Enabled = false;
            cbxMartes.Enabled = false;
            cbxMiercoles.Enabled = false;
            cbxJueves.Enabled = false;
            cbxViernes.Enabled = false;
            cbxSabado.Enabled = false;
            cbxDomingo.Enabled = false;
        }

        // Intenta abrir la conexión TCP y solo libera los recursos si ocurre un fallo al conectar
        private bool ConectarServidor()
        {
            if (clienteRemoto != null && clienteRemoto.Connected && flujoRed != null)
            {
                return true;
            }

            try
            {
                CerrarConexion();
                clienteRemoto = new TcpClient(DIRECCION_SERVIDOR, Protocolo.Protocolo.PUERTO_RED);
                flujoRed = clienteRemoto.GetStream();
                return true;
            }
            catch (SocketException ex)
            {
                CerrarConexion();
                MessageBox.Show(
                    "No se pudo establecer conexión con el servidor: " + ex.Message,
                    "ERROR");
                return false;
            }
        }

        // Envía las credenciales mediante la clase Protocolo y habilita el panel de placas si el acceso es aprobado
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Se requiere el ingreso de usuario y contraseña.", "ADVERTENCIA");
                return;
            }

            if (!ConectarServidor())
            {
                return;
            }

            string[] credenciales = new[] { usuario, clave };
            if (!protocolo.HazOperacion(flujoRed, Protocolo.Protocolo.COMANDO_INGRESO, credenciales))
            {
                CerrarConexion();
                MessageBox.Show(protocolo.MensajeRespuesta, "ERROR");
                return;
            }

            if (protocolo.EstadoRespuesta == Protocolo.Protocolo.ESTADO_OK &&
                protocolo.MensajeRespuesta == Protocolo.Protocolo.ACCESO_CONCEDIDO)
            {
                pnlPlaca.Enabled = true;
                pnlLogin.Enabled = false;
                MessageBox.Show("Acceso concedido.", "INFORMACIÓN");
                txtModelo.Focus();
            }
            else
            {
                pnlPlaca.Enabled = false;
                pnlLogin.Enabled = true;
                MessageBox.Show("No se pudo ingresar, revise sus credenciales o intente nuevamente.", "ERROR");
                txtUsuario.Focus();
            }
        }

        // Solicita al servidor el cálculo del día de restricción para los datos del vehículo ingresados
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text.Trim().Replace(' ', '-');
            string marca = txtMarca.Text.Trim().Replace(' ', '-');
            string placa = txtPlaca.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(placa))
            {
                MessageBox.Show("Complete el modelo, la marca y la placa antes de consultar.", "ADVERTENCIA");
                return;
            }

            string[] datosVehiculo = new[] { modelo, marca, placa };
            if (!protocolo.HazOperacion(flujoRed, Protocolo.Protocolo.COMANDO_CALCULO, datosVehiculo))
            {
                MessageBox.Show(protocolo.MensajeRespuesta, "ERROR");
                return;
            }

            if (protocolo.EstadoRespuesta == Protocolo.Protocolo.ESTADO_NOK)
            {
                MessageBox.Show("Solicitud rechazada: " + protocolo.MensajeRespuesta, "ERROR");
                ActualizarDiasRestriccion(Protocolo.Protocolo.SIN_RESTRICCION);
            }
            else
            {
                string[] partesRespuesta = protocolo.MensajeRespuesta.Split(' ');
                MessageBox.Show("Se recibió: " + protocolo.MensajeRespuesta, "INFORMACIÓN");

                if (partesRespuesta.Length >= 2 && byte.TryParse(partesRespuesta[1], out byte indicadorDia))
                {
                    ActualizarDiasRestriccion(indicadorDia);
                }
            }
        }

        // Consulta al servidor cuántas validaciones válidas de placa lleva acumuladas este cliente
        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            if (!protocolo.HazOperacion(flujoRed, Protocolo.Protocolo.COMANDO_CONTADOR))
            {
                MessageBox.Show(protocolo.MensajeRespuesta, "ERROR");
                return;
            }

            if (protocolo.EstadoRespuesta == Protocolo.Protocolo.ESTADO_NOK)
            {
                MessageBox.Show(protocolo.MensajeRespuesta, "INFORMACIÓN");
            }
            else
            {
                MessageBox.Show(
                    "El número de pedidos válidos realizados desde este cliente es: " + protocolo.MensajeRespuesta,
                    "INFORMACIÓN");
            }
        }

        // Marca únicamente la casilla del día que coincide con el indicador devuelto por el protocolo
        private void ActualizarDiasRestriccion(byte indicadorDia)
        {
            cbxLunes.Checked = (indicadorDia == Protocolo.Protocolo.INDICADOR_LUNES);
            cbxMartes.Checked = (indicadorDia == Protocolo.Protocolo.INDICADOR_MARTES);
            cbxMiercoles.Checked = (indicadorDia == Protocolo.Protocolo.INDICADOR_MIERCOLES);
            cbxJueves.Checked = (indicadorDia == Protocolo.Protocolo.INDICADOR_JUEVES);
            cbxViernes.Checked = (indicadorDia == Protocolo.Protocolo.INDICADOR_VIERNES);
            cbxSabado.Checked = false;
            cbxDomingo.Checked = false;
        }

        // Cierra de forma ordenada el flujo y el socket cuando el usuario sale de la ventana
        private void FrmValidador_FormClosing(object sender, FormClosingEventArgs e)
        {
            CerrarConexion();
        }

        // Cierra de forma segura el flujo de datos y el cliente TCP si están activos,
        // y limpia las referencias para liberar recursos de red
        private void CerrarConexion()
        {
            flujoRed?.Close();
            flujoRed = null;

            clienteRemoto?.Close();
            clienteRemoto = null;
        }
    }
}
