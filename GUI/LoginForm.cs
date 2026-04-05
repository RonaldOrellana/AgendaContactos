using AgendaContactos.BLL;
using System;
using System.Windows.Forms;

namespace AgendaContactos.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                UsuarioBLL usuarioBLL = new UsuarioBLL();
                usuarioBLL.AsegurarUsuarioPorDefecto();
            }
            catch
            {
                // Si no se puede crear el usuario por defecto, la app sigue arrancando.
                // El login mostrará el error si la base de datos no está disponible.
            }

            Application.Run(new LoginForm());
        }
    }
}
