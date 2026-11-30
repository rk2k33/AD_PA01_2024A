using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cliente
{
    /*
     * Clase Program
     * Inicia la aplicación de escritorio del cliente y abre el formulario principal de validación.
     */
    static class Program
    {
        // Punto de entrada principal para la aplicación
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmValidador());
        }
    }
}
