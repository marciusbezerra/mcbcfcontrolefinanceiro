using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MCBCF.Dados;

namespace MCBCF
{
    public partial class fmLogin : Form
    {
        public fmLogin()
        {
            InitializeComponent();
        }

        private int Tentativas;

        private bool ValidarUsuario()
        {
            Util.UsuarioLogado = Util.GetUsuario(txLogin.Text);

            if (Util.UsuarioLogado == null) return false;

            if (Util.UsuarioLogado.Senha == Util.GerarHash(txSenha.Text))
                return true;
            else
                return false;
        }

        private void btEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarUsuario())
                {
                    Tentativas++;
                    lbTentativas.Text = string.Format("{0}ª Tentativa", Tentativas + 1);
                    txLogin.Focus();
                    throw new Exception("Login e/ou senha não localizados no sistema!");
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
                if (Tentativas >= 3)
                {
                    DialogResult = DialogResult.Cancel;
                }
            }
        }

        private void fmLogin_Load(object sender, EventArgs e)
        {
            Tentativas = 0;
            VerificarAdmins();
        }

        private void VerificarAdmins()
        {
            try
            {
                Usuarios usu = new Usuarios();
                usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
                usu.Where.Admin.Value = true;
                if (!usu.Query.Load())
                {
                    Util.MsgInfo("O sistema está sem administrador. Ao clicar OK será criado um usuário da administração");
                    usu.AddNew();
                    usu.Usuario = "ADMIN";
                    usu.Senha = Util.GerarHash("SISTEMA");
                    usu.Admin = true;
                    usu.Save();
                    Util.MsgInfo("O usuário ADMIN foi criado com sucesso");
                }
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }
    }
}