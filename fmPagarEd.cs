using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MCBCF.Dados;
using Microsoft.VisualBasic;
using MyGeneration.dOOdads;

namespace MCBCF
{
    public partial class fmPagarEd : Form
    {
        public fmPagarEd()
        {
            InitializeComponent();
        }

        private void DefinirDicas()
        {
            ttDicas.SetToolTip(cbCategoria, "Listagem de categorias cadastradas.\nPressione INSERT para inserir nova.");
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
            dtVencimento.Value = DateTime.Now.Date;
            txHistorico.Clear();
            cbCategoria.SelectedValue = 0;
            nuValor.Value = 0;
            ckQuidada.Checked = false;
            CheckQuitada();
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

            if (ckQuidada.Checked)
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

            if (registro == null)
            {
                DateTime dtiniVenc = new DateTime(dtVencimento.Value.Year, dtVencimento.Value.Month, 1);
                DateTime dtfinVenc = dtiniVenc.AddMonths(1).AddDays(-1);
                
                Pagar regTmp = new Pagar();
                regTmp.Query.FlushWhereParameters();
                regTmp.Where.Valor.Value = nuValor.Value;
                regTmp.Where.Valor.Operator = WhereParameter.Operand.Equal;
                regTmp.Query.AddConjunction(WhereParameter.Conj.And);
                regTmp.Query.OpenParenthesis();
                regTmp.Where.DataVencimento.BetweenBeginValue = dtiniVenc;
                regTmp.Where.DataVencimento.BetweenEndValue = dtfinVenc;
                regTmp.Where.DataVencimento.Operator = WhereParameter.Operand.Between;
                if (ckQuidada.Checked)
                {
                    regTmp.Query.AddConjunction(WhereParameter.Conj.Or);
                    regTmp.Query.OpenParenthesis();
                    DateTime dtiniPgto = new DateTime(dtPagamento.Value.Year, dtPagamento.Value.Month, 1);
                    DateTime dtfinPgto = dtiniPgto.AddMonths(1).AddDays(-1);
                    regTmp.Where.DataPagamento.Conjuction = WhereParameter.Conj.Or;
                    regTmp.Where.DataPagamento.BetweenBeginValue = dtiniPgto;
                    regTmp.Where.DataPagamento.BetweenEndValue = dtfinPgto;
                    regTmp.Where.DataPagamento.Operator = WhereParameter.Operand.Between;
                    regTmp.Where.Paga.Value = true;
                    regTmp.Where.Paga.Operator = WhereParameter.Operand.Equal;
                    regTmp.Where.Paga.Conjuction = WhereParameter.Conj.Or;
                    regTmp.Query.CloseParenthesis();
                }
                regTmp.Query.CloseParenthesis();
                regTmp.Where.Usuario.Value = Util.UsuarioLogado.Id;
                regTmp.Where.Usuario.Operator = WhereParameter.Operand.Equal;
                regTmp.ConnectionString = Pagar.DefaultConnectionStringConfig;
                if (regTmp.Query.Load())
                {
                    StringBuilder msg = new StringBuilder();
                    msg.AppendLine("Existem contas próximas com valor parecido:");
                    msg.AppendLine();
                    while (!regTmp.EOF)
                    {
                        msg.AppendFormat("{0} - {1}\n", regTmp.DataVencimento, regTmp.Historico);
                        regTmp.MoveNext();
                    }
                    msg.AppendLine();
                    msg.AppendLine("Continuar?");
                    if (!Util.ConfirmaSim(msg.ToString()))
                        throw new Exception("Conta supostamente repetida!");
                }

            }

        }

        private void PreencherCampos()
        {
            lbId.Text = registro.Id.ToString().Trim();
            cbUsuario.SelectedValue = registro.Usuario;
            dtVencimento.Value = registro.DataVencimento;
            txHistorico.Text = registro.Historico.ToString();
            cbCategoria.SelectedValue = registro.IdCategoria;
            nuValor.Value = registro.Valor;
            ckQuidada.Checked = registro.Paga;
            CheckQuitada();
            dtPagamento.Value = registro.DataPagamento;
            nuValorPago.Value = registro.ValorPago;
        }

        private void AdicionarRegistro()
        {
            ValidarDados();
            Pagar pag = new Pagar();
            pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
            pag.AddNew();
            pag.Usuario = int.Parse(cbUsuario.SelectedValue.ToString());
            pag.DataCadastro = DateTime.Now.Date;
            pag.DataVencimento = dtVencimento.Value.Date;
            pag.Historico = txHistorico.Text.Trim();
            pag.IdCategoria = int.Parse(cbCategoria.SelectedValue.ToString());
            pag.Valor = nuValor.Value;
            pag.Paga = ckQuidada.Checked;
            pag.DataPagamento = dtPagamento.Value.Date;
            pag.ValorPago = nuValorPago.Value;
            pag.Save();
            registro = pag;
        }

        private void ModificarRegistro()
        {
            ValidarDados();
            registro.Usuario = int.Parse(cbUsuario.SelectedValue.ToString());
            registro.DataVencimento = dtVencimento.Value.Date;
            registro.Historico = txHistorico.Text.Trim();
            registro.IdCategoria = int.Parse(cbCategoria.SelectedValue.ToString());
            registro.Valor = nuValor.Value;
            registro.Paga = ckQuidada.Checked;
            registro.DataPagamento = dtPagamento.Value.Date;
            registro.ValorPago = nuValorPago.Value;
            registro.Save();
        }

        private void fmPagarEd_Load(object sender, EventArgs e)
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

        private void CheckQuitada()
        {
            dtPagamento.Enabled = ckQuidada.Checked;
            nuValorPago.Enabled = ckQuidada.Checked;
            if (!ckQuidada.Checked) nuValorPago.Value = 0;
            if (ckQuidada.Checked)
            {
                if (!dtPagamento.Checked) dtPagamento.Value = dtVencimento.Value;
                dtPagamento.Checked = true;
                if (nuValorPago.Value <= 0) nuValorPago.Value = nuValor.Value;
                dtPagamento.Focus();
            }
        }

        private void ckQuidada_CheckedChanged(object sender, EventArgs e)
        {
            CheckQuitada();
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