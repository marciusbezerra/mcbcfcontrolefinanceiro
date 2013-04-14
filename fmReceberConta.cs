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
    public partial class fmReceberConta : Form
    {
        public fmReceberConta()
        {
            InitializeComponent();
        }

        private Receber registro;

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

        private void LimparCampos()
        {
            Text = "Recebido: " + registro.Historico;
            dtRecebido.Value = DateTime.Now.Date;
            nuValorRecebido.Value = registro.Valor;
            dtRecebido.Focus();
        }

        private void ValidarDados()
        {
            if (!dtRecebido.Checked)
            {
                dtRecebido.Focus();
                throw new Exception("O campo data que recebeu é obrigatório!");
            }

            if (nuValorRecebido.Value < 0)
            {
                nuValorRecebido.Focus();
                throw new Exception("O campo valor recebido não pode ser negativo!");
            }

            if (nuValorRecebido.Value == 0 && !Util.ConfirmaOk("Valor recebido igual a zero. Continuar?"))
            {
                nuValorRecebido.Focus();
                throw new Exception("Corrija o campo valor recebido!");
            }
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Recebido = true;
            registro.DataRecebido = dtRecebido.Value.Date;
            registro.ValorRecebido = nuValorRecebido.Value;
            registro.Save();
        }

        private void fmReceberConta_Load(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Seleciona(object sender, EventArgs e)
        {
            if (sender is NumericUpDown) ((NumericUpDown)sender).Select(0, 255);
        }

        private void btReceber_Click(object sender, EventArgs e)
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
    }
}