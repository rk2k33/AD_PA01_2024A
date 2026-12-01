using System;
using System.Windows.Forms;

namespace Cliente
{
    static class Program
    {
        // Punto de entrada principal para la aplicación cliente
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmValidador());
        }
    }
}
