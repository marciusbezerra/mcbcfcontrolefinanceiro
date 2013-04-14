using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MCBCF.Dados;
using MyGeneration.dOOdads;

namespace MCBCF
{
    public partial class fmReceberEd : Form
    {
        public fmReceberEd()
        {
            InitializeComponent();
        }

        private void DefinirDicas()
        {
            ttDicas.SetToolTip(cbCategoria, "Listagem de categorias cadastradas.\nPressione INSERT para inserir nova.");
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

        private void CarregarUsuarios()
        {
            object objSelUsuario = cbUsuario.SelectedValue;
            int intSelUsuario = 0;
            if (objSelUsuario != null) intSelUsuario = int.Parse(objSelUsuario.ToString());
            Usuarios usu = new Usuarios();
            usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
            usu.Query.AddOrderBy(Usuarios.ColumnNames.Usuario,
            WhereParameter.Dir.ASC);

            dsUsuarios.Usuarios.Clear();
            dsUsuarios.Usuarios.Load(usu.Query.ReturnReader());

            dsUsuarios.UsuariosRow usuRow = dsUsuarios.Usuarios.NewUsuariosRow();
            usuRow.Id = 0;
            usuRow.Usuario = "(SELECIONE)";
            dsUsuarios.Usuarios.Rows.InsertAt(usuRow, 0);

            usuariosBindingSource.Position = usuariosBindingSource.Find("Id", intSelUsuario);
        }

        private void CarregarCategorias()
        {
            object objSelCategoria = cbCategoria.SelectedValue;
            int intSelCategoria = 0;
            if (objSelCategoria != null) intSelCategoria = int.Parse(objSelCategoria.ToString());
            Categorias cat = new Categorias();
            cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
            cat.Query.AddOrderBy(Categorias.ColumnNames.Descricao,
            WhereParameter.Dir.ASC);

            dsCategorias.Categorias.Clear();
            dsCategorias.Categorias.Load(cat.Query.ReturnReader());

            dsCategorias.CategoriasRow catRow = dsCategorias.Categorias.NewCategoriasRow();
            catRow.Id = 0;
            catRow.Descricao = "(SELECIONE)";
            dsCategorias.Categorias.Rows.InsertAt(catRow, 0);

            categoriasBindingSource.Position = categoriasBindingSource.Find("Id", intSelCategoria);
        }

        private void LimparCampos()
        {
            lbId.Text = "(Automático)";
            cbUsuario.SelectedValue = Util.UsuarioLogado.Id;
            dtReceber.Value = DateTime.Now.Date;
            txHistorico.Clear();
            cbCategoria.SelectedValue = 0;
            nuValor.Value = 0;
            ckRecebido.Checked = false;
            CheckRecebido();
        }

        private void ValidarDados()
        {
            if (cbUsuario.SelectedValue.Equals(0))
            {
                if (cbUsuario.Enabled) cbUsuario.Focus();
                throw new Exception("O campo usuário é obrigatório!");
            }

            if (txHistorico.Text.Trim() == string.Empty)
            {
                txHistorico.Focus();
                throw new Exception("O campo histórico é obrigatório!");
            }

            if (cbCategoria.SelectedValue.Equals(0))
            {
                cbCategoria.Focus();
                throw new Exception("O campo categoria é obrigatório!");
            }

            if (nuValor.Value <= 0)
            {
                nuValor.Focus();
                throw new Exception("O campo valor deve ser maior que 0!");
            }

            if (ckRecebido.Checked)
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
        }

        private void PreencherCampos()
        {
            lbId.Text = registro.Id.ToString().Trim();
            cbUsuario.SelectedValue = registro.Usuario;
            dtReceber.Value = registro.DataReceber;
            txHistorico.Text = registro.Historico.ToString();
            cbCategoria.SelectedValue = registro.IdCategoria;
            nuValor.Value = registro.Valor;
            ckRecebido.Checked = registro.Recebido;
            CheckRecebido();
            dtRecebido.Value = registro.DataRecebido;
            nuValorRecebido.Value = registro.ValorRecebido;
        }

        private void AdicionarRegistro()
        {
            ValidarDados();
            Receber rec = new Receber();
            rec.ConnectionString = Receber.DefaultConnectionStringConfig;
            rec.AddNew();
            rec.Usuario = int.Parse(cbUsuario.SelectedValue.ToString());
            rec.DataCadastro = DateTime.Now.Date;
            rec.DataReceber = dtReceber.Value.Date;
            rec.Historico = txHistorico.Text.Trim();
            rec.IdCategoria = int.Parse(cbCategoria.SelectedValue.ToString());
            rec.Valor = nuValor.Value;
            rec.Recebido = ckRecebido.Checked;
            rec.DataRecebido = dtRecebido.Value.Date;
            rec.ValorRecebido = nuValorRecebido.Value;
            rec.Save();
            registro = rec;
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Usuario = int.Parse(cbUsuario.SelectedValue.ToString());
            registro.DataReceber = dtReceber.Value.Date;
            registro.Historico = txHistorico.Text.Trim();
            registro.IdCategoria = int.Parse(cbCategoria.SelectedValue.ToString());
            registro.Valor = nuValor.Value;
            registro.Recebido = ckRecebido.Checked;
            registro.DataRecebido = dtRecebido.Value.Date;
            registro.ValorRecebido = nuValorRecebido.Value;
            registro.Save();
        }

        private void fmReceberEd_Load(object sender, EventArgs e)
        {
            DefinirDicas();
            CarregarUsuarios();
            CarregarCategorias();
            if (registro == null)
            {
                LimparCampos();
            }
            else
            {
                PreencherCampos();
            }
            cbUsuario.Enabled = Util.UsuarioLogado.Admin;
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

        private void Seleciona(object sender, EventArgs e)
        {
            if (sender is TextBox) ((TextBox)sender).SelectAll();
            if (sender is NumericUpDown) ((NumericUpDown)sender).Select(0, 255);
        }

        private void CheckRecebido()
        {
            dtRecebido.Enabled = ckRecebido.Checked;
            nuValorRecebido.Enabled = ckRecebido.Checked;
            if (!ckRecebido.Checked) nuValorRecebido.Value = 0;
            if (ckRecebido.Checked)
            {
                if (!dtRecebido.Checked) dtRecebido.Value = dtReceber.Value;
                dtRecebido.Checked = true;
                if (nuValorRecebido.Value <= 0) nuValorRecebido.Value = nuValor.Value;
                dtRecebido.Focus();
            }
        }

        private void ckRecebido_CheckedChanged(object sender, EventArgs e)
        {
            CheckRecebido();
        }

        private void cbCategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                e.SuppressKeyPress = true;
                fmCategoriasEd catEd = new fmCategoriasEd();
                catEd.Registro = null;
                if (catEd.ShowDialog() == DialogResult.OK)
                {
                    CarregarCategorias();
                    categoriasBindingSource.Position =
                        categoriasBindingSource.Find("Id", catEd.Registro.Id);
                }
            }
        }
    }
}