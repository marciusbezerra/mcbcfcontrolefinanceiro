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
    public partial class fmUsuariosEd : Form
    {
        public fmUsuariosEd()
        {
            InitializeComponent();
        }

        private Usuarios registro;

        internal Usuarios Registro
        {
            get
            {
                return registro;
            }
            set
            {
                registro = value;
            }
        }

        private void LimparCampos()
        {
            lbId.Text = "(Automático)";
            txLogin.Clear();
            ckAdm.Checked = false;
            txSenhaComfirmacao.Clear();
            txSenhaNova.Clear();
            txSenhaAtual.Clear();
            txLogin.Focus();
        }

        //        lbId;
        //txLogin;
        //ckAdm;
        //txSenhaAtual;
        //txSenhaNova;
        //txSenhaComfirmacao;

        private void ValidarDados()
        {

            if (txLogin.Text.Trim().Length < 4)
            {
                txLogin.Focus();
                throw new Exception("O login deve ter o mínimo de 4 catacteres!");
            }

            if (txLogin.Text.Trim() == "ADMIN" && registro != null && registro.Usuario != "ADMIN")
            {
                txLogin.Focus();
                throw new Exception("O login ADMIN é reservado ao sistema!");
            }

            if ((txLogin.Text.Trim() == "ADMIN") && (registro == null || (registro != null && registro.Usuario != "ADMIN")))
            {
                txLogin.Focus();
                throw new Exception("O login ADMIN é reservado ao sistema!");
            }

            Usuarios usu = Util.GetUsuario(txLogin.Text.Trim());

            if ((registro == null && usu != null) || (registro != null && usu != null && !registro.Id.Equals(usu.Id)))
            {
                txLogin.Focus();
                throw new Exception("Já existe um usuário com este mesmo login!");
            }

            if (!TestaChars(txLogin.Text.Trim()))
            {
                txLogin.Focus();
                throw new Exception("Apenas caracteres de 'a' a 'z', 'A' a 'Z' e de '0' a '9' são aceitos. Espaços não são aceitos!");
            }

            if (txSenhaAtual.Enabled)
            {
                if (txSenhaAtual.Text.Trim().Length < 4)
                {
                    txSenhaAtual.Focus();
                    throw new Exception("A senha atual deve ter o mínimo de 4 catacteres!");
                }

                string hashSenhaAtual = Util.GerarHash(txSenhaAtual.Text.Trim());

                if (!hashSenhaAtual.Equals(registro.Senha))
                {
                    txSenhaAtual.Focus();
                    throw new Exception("A senha atual não confere!");
                }
            }

            if (txSenhaNova.Text.Trim().Length < 4)
            {
                txSenhaNova.Focus();
                throw new Exception("A senha deve ter o mínimo de 4 catacteres!");
            }

            if (!TestaChars(txSenhaNova.Text.Trim()))
            {
                txSenhaNova.Focus();
                throw new Exception("Apenas caracteres de 'a' a 'z', 'A' a 'Z' e de '0' a '9' são aceitos. Espaços não são aceitos!");
            }

            if (!txSenhaNova.Text.Equals(txSenhaComfirmacao.Text))
            {
                txSenhaComfirmacao.Focus();
                throw new Exception("A senha não foi confirmada corretamente!");
            }

            if (txSenhaComfirmacao.Text.Trim() == string.Empty)
            {
                txSenhaComfirmacao.Focus();
                throw new Exception("O campo confirmação da senha é obrigatório!");
            }
        }

        private void PreencherCampos()
        {
            lbId.Text = registro.Id.ToString().Trim();
            txLogin.Text = registro.Usuario.Trim();
            ckAdm.Checked = registro.Admin;
        }

        private void AdicionarRegistro()
        {
            ValidarDados();
            Usuarios usu = new Usuarios();
            usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
            usu.AddNew();
            usu.Usuario = txLogin.Text.Trim();
            usu.Senha = Util.GerarHash(txSenhaNova.Text.Trim());
            usu.Admin = ckAdm.Checked;
            usu.Save();
            registro = usu;
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Usuario = txLogin.Text.Trim();
            registro.Senha = Util.GerarHash(txSenhaNova.Text.Trim());
            registro.Admin = ckAdm.Checked;
            registro.Save();
        }

        private bool TestaChars(string texto)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
            for (int i = 0; i < texto.Length; i++)
                if (chars.IndexOf(texto.ToLower()[i]) == -1)
                    return false;
            return true;
        }

        private void fmUsuariosEd_Load(object sender, EventArgs e)
        {
                if (registro == null)
                {
                    txSenhaAtual.Enabled = false;
                    LimparCampos();
                }
                else
                {
                    txSenhaAtual.Enabled = true;
                    PreencherCampos();
                }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btCredenciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (registro == null)
                {
                    AdicionarRegistro();
                }
                else
                {
                    ModificarRegistro();
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

    }
}