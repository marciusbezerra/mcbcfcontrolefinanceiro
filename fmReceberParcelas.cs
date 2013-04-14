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
    public partial class fmReceberParcelas : Form
    {
        public fmReceberParcelas()
        {
            InitializeComponent();
        }

        private Receber registro;
        private Receber registroBase;
        private DateTime dataReceber;
        private int numParcela;

        internal Receber RegistroBase
        {
            get
            {
                return registroBase;
            }
            set
            {
                registroBase = value;
            }
        }

        internal Receber Registro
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

        public DateTime DataReceber
        {
            get { return dataReceber; }
            set { dataReceber = value; }
        }

        public int NumParcela
        {
            get { return numParcela; }
            set { numParcela = value; }
        }

        private void LimparCampos()
        {
            Text = string.Format("{0}ª Recebimento", numParcela);
            dtReceber.Value = dataReceber;
            txHistorico.Text = registroBase.Historico;
            nuValor.Value = registroBase.Valor;
            dtReceber.Focus();
        }

        private void ValidarDados()
        {

            if (txHistorico.Text.Trim() == string.Empty)
            {
                txHistorico.Focus();
                throw new Exception("O campo histórico é obrigatório!");
            }

            if (nuValor.Value <= 0)
            {
                nuValor.Focus();
                throw new Exception("O campo valor deve ser maior que 0!");
            }
        }

        private void AdicionarRegistro()
        {
            ValidarDados();
            Receber rec = new Receber();
            rec.ConnectionString = Receber.DefaultConnectionStringConfig;
            rec.AddNew();
            rec.Usuario = registroBase.Usuario;
            rec.DataCadastro = DateTime.Now.Date;
            rec.DataReceber = dtReceber.Value.Date;
            rec.Historico = txHistorico.Text.Trim();
            rec.IdCategoria = registroBase.IdCategoria;
            rec.Valor = nuValor.Value;
            rec.Recebido = false;
            rec.DataRecebido = DateTime.MinValue.Date;
            rec.ValorRecebido = 0;
            rec.Save();
            registro = rec;
        }

        private void Seleciona(object sender, EventArgs e)
        {
            if (sender is TextBox) ((TextBox)sender).SelectAll();
            if (sender is NumericUpDown) ((NumericUpDown)sender).Select(0, 255);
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
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void fmReceberParcelas_Load(object sender, EventArgs e)
        {
            if (registro == null)
            {
                LimparCampos();
            }
        }
    }
}