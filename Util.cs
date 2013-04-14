using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using MCBCF.Dados;
using MyGeneration.dOOdads;
using System.Data;
using System.Security.Cryptography;

namespace MCBCF
{
    class Util
    {

        internal static Usuarios UsuarioLogado;

        internal static void MsgErro(string msg)
        {
            MessageBox.Show(msg, "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal static void MsgInfo(string msg)
        {
            MessageBox.Show(msg, "Informação!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        internal static bool ConfirmaSim(string msg)
        {
            return (MessageBox.Show(msg, "Confirma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
        }

        internal static bool ConfirmaOk(string msg)
        {
            return (MessageBox.Show(msg, "Confirma", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK);
        }
        
        internal static void SalvarPosicaoForm(Form f)
        {
            string pathReg = "Software\\" + Application.CompanyName + "\\" + Application.ProductName + "\\" + Application.ProductVersion;

            RegistryKey key = Registry.CurrentUser.CreateSubKey(pathReg + "\\" + f.Name);

            if (key != null)
            {
                try
                {
                    key.SetValue("Top", f.Top.ToString());
                    key.SetValue("Left", f.Left.ToString());
                    key.SetValue("Height", f.Height.ToString());
                    key.SetValue("Width", f.Width.ToString());
                    key.SetValue("Maximize", (f.WindowState == FormWindowState.Maximized));
                    key.Flush();
                }
                finally
                {
                    key.Close();
                }
            }
        }

        internal static void RestauraPosicaoForm(Form f)
        {
            string pathReg = "Software\\" + Application.CompanyName + "\\" + Application.ProductName + "\\" + Application.ProductVersion;

            RegistryKey key = Registry.CurrentUser.OpenSubKey(pathReg + "\\" + f.Name);

            if (key != null)
            {
                try
                {
                    bool maximizado = bool.Parse(key.GetValue("Maximize", false).ToString());
                    if (maximizado)
                    {
                        f.WindowState = FormWindowState.Maximized;
                    }
                    else
                    {
                        f.Top = int.Parse(key.GetValue("Top", f.Top).ToString());
                        f.Left = int.Parse(key.GetValue("Left", f.Left).ToString());
                        f.Height = int.Parse(key.GetValue("Height", f.Height).ToString());
                        f.Width = int.Parse(key.GetValue("Width", f.Width).ToString());
                    }
                }
                finally
                {
                    key.Close();
                }
            }
        }

        internal static string GerarHash(string texto)
        {
            byte[] tmpSource = ASCIIEncoding.ASCII.GetBytes(texto);
            byte[] tmpHash = new MD5CryptoServiceProvider().ComputeHash(tmpSource);
            return ByteArrayToString(tmpHash);
        }

        private static string ByteArrayToString(byte[] arrInput)
        {
            int i;
            StringBuilder sOutput = new StringBuilder(arrInput.Length);
            for (i = 0; i < arrInput.Length - 1; i++)
            {
                sOutput.Append(arrInput[i].ToString("X2"));
            }
            return sOutput.ToString();
        }

        internal static Usuarios GetUsuario(string login)
        {
            Usuarios usu = new Usuarios();
            usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
            usu.Where.Usuario.Value = login;
            usu.Where.Usuario.Operator = WhereParameter.Operand.Equal;
            if (usu.Query.Load())
                return usu;
            else
                return null;
        }
    }
}
