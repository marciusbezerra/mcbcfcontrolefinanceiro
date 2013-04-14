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
    public partial class fmPagarParcelas : Form
    {
        public fmPagarParcelas()
        {
            InitializeComponent();
        }

        private Pagar registro;
        private Pagar registroBase;
        private DateTime dataVencimento;
        private int numParcela;

        internal Pagar RegistroBase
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

        internal Pagar Registro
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

        public DateTime DataVencimento
        {
            get { return dataVencimento; }
            set { dataVencimento = value; }
        }

        public int NumParcela
        {
            get { return numParcela; }
            set { numParcela = value; }
        }

        private void LimparCampos()
        {
            Text = string.Format("{0}ª Parcela", numParcela);
            dtVencimento.Value = dataVencimento;
            txHistorico.Text = registroBase.Historico + " (PARCELADO)";
            nuValor.Value = registroBase.Valor;
            dtVencimento.Focus();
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
            Pagar pag = new Pagar();
            pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
            pag.AddNew();
            pag.Usuario = registroBase.Usuario;
            pag.DataCadastro = DateTime.Now.Date;
            pag.DataVencimento = dtVencimento.Value.Date;
            pag.Historico = txHistorico.Text.Trim();
            pag.IdCategoria = registroBase.IdCategoria;
            pag.Valor = nuValor.Value;
            pag.Paga = false;
            pag.DataPagamento = DateTime.MinValue.Date;
            pag.ValorPago = 0;
            pag.Save();
            registro = pag;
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

        private void fmPagarParcelas_Load(object sender, EventArgs e)
        {
            if (registro == null)
            {
                LimparCampos();
            }
        }
    }
}