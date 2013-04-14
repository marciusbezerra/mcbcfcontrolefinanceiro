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
    public partial class fmCategoriasEd : Form
    {

        private Categorias registro;

        internal Categorias Registro 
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
            txDescricao.Clear();
        }

        private void ValidarDados()
        {
            if (txDescricao.Text.Trim() == string.Empty)
            {
                txDescricao.Focus();
                throw new Exception("O campo descrição é obrigatório!");
            }
        }

        private void PreencherCampos()
        {
            lbId.Text = registro.Id.ToString().Trim();
            txDescricao.Text = registro.Descricao.Trim();
        }

        private void AdicionarRegistro()
        {
            ValidarDados();
            Categorias cat = new Categorias();
            cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
            cat.AddNew();
            cat.Descricao = txDescricao.Text.Trim();
            cat.Save();
            registro = cat;
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Descricao = txDescricao.Text.Trim();
            registro.Save();
        }

        public fmCategoriasEd()
        {
            InitializeComponent();
        }

        private void fmCategoriasEd_Load(object sender, EventArgs e)
        {
            if (registro == null)
            {
                LimparCampos();
            }
            else
            {
                PreencherCampos();
            }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btSalvar_Click(object sender, EventArgs e)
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