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
    public partial class fmQuitarConta : Form
    {
        public fmQuitarConta()
        {
            InitializeComponent();
        }

        private Pagar registro;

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

        private void LimparCampos()
        {
            Text = "Quitar: " + registro.Historico;
            dtPagamento.Value = DateTime.Now.Date;
            nuValorPago.Value = registro.Valor;
            dtPagamento.Focus();
        }

        private void ValidarDados()
        {
            if (!dtPagamento.Checked)
            {
                dtPagamento.Focus();
                throw new Exception("O campo data de pagamento é obrigatório!");
            }

            if (nuValorPago.Value < 0)
            {
                nuValorPago.Focus();
                throw new Exception("O campo valor pago não pode ser negativo!");
            }

            if (nuValorPago.Value == 0 && !Util.ConfirmaOk("Valor pago igual a zero. Continuar?"))
            {
                nuValorPago.Focus();
                throw new Exception("Corrija o campo valor pago!");
            }
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Paga = true;
            registro.DataPagamento = dtPagamento.Value.Date;
            registro.ValorPago = nuValorPago.Value;
            registro.Save();
        }

        private void fmQuitarConta_Load(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btCanelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                ModificarRegistro();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void Seleciona(object sender, EventArgs e)
        {
            if (sender is NumericUpDown) ((NumericUpDown)sender).Select(0, 255);
        }
    }
}