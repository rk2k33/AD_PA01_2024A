using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using Protocolo;

namespace Cliente
{
    public partial class FrmValidador : Form
    {
        private TcpClient remoto;
        private NetworkStream flujo;

        public FrmValidador()
        {
            InitializeComponent();
        }

        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                remoto = new TcpClient("127.0.0.1", 8080);
                flujo = remoto.GetStream();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("No se pudo establecer conexión " + ex.Message, "ERROR");
                // si no se pudo conectar, dejamos flujo/remoto en null para que el UI reaccione
            }

            // Los controles que dependen de login
            panPlaca.Enabled = false;
            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkDomingo.Enabled = false;
            chkSabado.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;
            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Se requiere el ingreso de usuario y contraseña", "ADVERTENCIA");
                return;
            }

            // Ya no construimos Pedido directamente en el formulario; usamos Protocolo para la operación
            Respuesta respuesta;
            try
            {
                respuesta = Protocolo.Protocolo.HazOperacion(flujo, "INGRESO", new[] { usuario, contraseña });
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "ERROR");
                return;
            }

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "OK" && respuesta.Mensaje == "ACCESO_CONCEDIDO")
            {
                panPlaca.Enabled = true;
                panLogin.Enabled = false;
                MessageBox.Show("Acceso concedido", "INFORMACIÓN");
                txtModelo.Focus();
            }
            else if (respuesta.Estado == "NOK" && respuesta.Mensaje == "ACCESO_NEGADO")
            {
                panPlaca.Enabled = false;
                panLogin.Enabled = true;
                MessageBox.Show("No se pudo ingresar, revise credenciales", "ERROR");
                txtUsuario.Focus();
            }
            else
            {
                MessageBox.Show("Respuesta: " + respuesta.Estado + " " + respuesta.Mensaje, "INFORMACIÓN");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text;
            string marca = txtMarca.Text;
            string placa = txtPlaca.Text;

            Respuesta respuesta = null;
            try
            {
                respuesta = Protocolo.Protocolo.HazOperacion(flujo, "CALCULO", new[] { modelo, marca, placa });
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message, "ERROR");
                return;
            }

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show("Error en la solicitud: " + respuesta.Mensaje, "ERROR");
                chkLunes.Checked = chkMartes.Checked = chkMiercoles.Checked = chkJueves.Checked = chkViernes.Checked = false;
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');
                MessageBox.Show("Se recibió: " + respuesta.Mensaje, "INFORMACIÓN");
                if (partes.Length >= 2 && byte.TryParse(partes[1], out byte resultado))
                {
                    chkLunes.Checked = (resultado == 0b00100000);
                    chkMartes.Checked = (resultado == 0b00010000);
                    chkMiercoles.Checked = (resultado == 0b00001000);
                    chkJueves.Checked = (resultado == 0b00000100);
                    chkViernes.Checked = (resultado == 0b00000010);
                }
                else
                {
                    // reset por seguridad
                    chkLunes.Checked = chkMartes.Checked = chkMiercoles.Checked = chkJueves.Checked = chkViernes.Checked = false;
                }
            }
        }

        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            Respuesta respuesta = null;
            try
            {
                respuesta = Protocolo.Protocolo.HazOperacion(flujo, "CONTADOR", new[] { "hola" });
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message, "ERROR");
                return;
            }

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show("Error en la solicitud: " + respuesta.Mensaje, "ERROR");
            }
            else
            {
                MessageBox.Show("El número de pedidos recibidos en este cliente es " + respuesta.Mensaje, "INFORMACIÓN");
            }
        }

        private void FrmValidador_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                flujo?.Close();
                if (remoto != null && remoto.Connected)
                {
                    remoto.Close();
                }
            }
            catch { /* ignora errores al cerrar */ }
        }
    }
}
