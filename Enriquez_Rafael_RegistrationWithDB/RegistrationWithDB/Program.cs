using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // the registration form is the first one that opens
            Application.Run(new FrmClubRegistration());
        }
    }
}
