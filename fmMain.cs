using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MCBCF
{
    public partial class fmMain : Form
    {

        fmCategorias cat = null;
        fmPagar pagar = null;
        fmReceber receber = null;
        fmContasPagas pagas = null;
        fmContasRecebidas recebidas = null;
        fmFluxoCaixa fluxo = null;
        fmUsuarios usuarios = null;

        public fmMain()
        {
            InitializeComponent();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cat == null || cat.IsDisposed)
            {
                cat = new fmCategorias();
                cat.MdiParent = this;
                cat.Show();
            }
            if (cat.WindowState == FormWindowState.Minimized) cat.WindowState = FormWindowState.Normal;
            cat.Activate();
        }

        private void contasAPagarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pagar == null || pagar.IsDisposed)
            {
                pagar = new fmPagar();
                pagar.MdiParent = this;
                pagar.Show();
            }
            if (pagar.WindowState == FormWindowState.Minimized) pagar.WindowState = FormWindowState.Normal;
            pagar.Activate();
        }

        private void contasAReceberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (receber == null || receber.IsDisposed)
            {
                receber = new fmReceber();
                receber.MdiParent = this;
                receber.Show();
            }
            if (receber.WindowState == FormWindowState.Minimized) receber.WindowState = FormWindowState.Normal;
            receber.Activate();
        }

        private void contasPagasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pagas == null || pagas.IsDisposed)
            {
                pagas = new fmContasPagas();
                pagas.MdiParent = this;
                pagas.Show();
            }
            if (pagas.WindowState == FormWindowState.Minimized) pagas.WindowState = FormWindowState.Normal;
            pagas.Activate();
        }

        private void contasRecebidasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (recebidas == null || recebidas.IsDisposed)
            {
                recebidas = new fmContasRecebidas();
                recebidas.MdiParent = this;
                recebidas.Show();
            }
            if (recebidas.WindowState == FormWindowState.Minimized) recebidas.WindowState = FormWindowState.Normal;
            recebidas.Activate();
        }

        private void fluxoDeCaixaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fluxo == null || fluxo.IsDisposed)
            {
                fluxo = new fmFluxoCaixa();
                fluxo.MdiParent = this;
                fluxo.Show();
            }
            if (fluxo.WindowState == FormWindowState.Minimized) fluxo.WindowState = FormWindowState.Normal;
            fluxo.Activate();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tsDataHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void fmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!Util.ConfirmaSim("Finalizar o sistemas?"))
            {
                e.Cancel = true;
                return;
            }
            Util.SalvarPosicaoForm(this);
        }

        private void fmMain_Load(object sender, EventArgs e)
        {
            try
            {
                Util.RestauraPosicaoForm(this);
                if (Util.UsuarioLogado == null)
                    throw new Exception("Nenhum usuário logado!");
                if (Util.UsuarioLogado.Admin)
                    tsUser.Text = Util.UsuarioLogado.Usuario + " (Admin.)";
                else
                    tsUser.Text = Util.UsuarioLogado.Usuario;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
                Application.Exit();
            }
        }

        private void usuáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (usuarios == null || usuarios.IsDisposed)
            {
                usuarios = new fmUsuarios();
                usuarios.MdiParent = this;
                usuarios.Show();
            }
            if (usuarios.WindowState == FormWindowState.Minimized) usuarios.WindowState = FormWindowState.Normal;
            usuarios.Activate();
        }

        private void ladoALadoVerticalmenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void ladoALadoHorizontalmenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        //frmMain.StatusBar1.Panels(2).Text = "Usuário: " &
    }
}