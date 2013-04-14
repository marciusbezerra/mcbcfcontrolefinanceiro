using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MCBCF.Dados;
using MCBCF.Properties;

namespace MCBCF
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Categorias.DefaultConnectionStringConfig = Settings.Default.MCBCFConnectionString;
//@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\Servicos\Para o CD RW\Prog\C# .NET\MCBCF - Controle Financeiro\MCBCF.mdb;User Id=;Password=";
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            fmLogin login = new fmLogin();

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new fmMain());
            }
        }
    }
}