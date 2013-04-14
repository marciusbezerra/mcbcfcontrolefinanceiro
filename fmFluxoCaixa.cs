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
    public partial class fmFluxoCaixa : Form
    {
        public fmFluxoCaixa()
        {
            InitializeComponent();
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
            usuRow.Usuario = "(TODOS)";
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
            catRow.Descricao = "(TODAS)";
            dsCategorias.Categorias.Rows.InsertAt(catRow, 0);

            categoriasBindingSourcePesquisa.Position = categoriasBindingSourcePesquisa.Find("Id", intSelCategoria);
        }

        private void CarregarListas()
        {
            CarregarUsuarios();
            CarregarCategorias();
        }

        private void CarregarFluxo(int usuario, DateTime ini, DateTime fim, string historico, int categoria)
        {
            dsFluxo.Clear();

            Pagar pag = new Pagar();
            pag.Where.DataVencimento.BetweenBeginValue = ini;
            pag.Where.DataVencimento.BetweenEndValue = fim;
            pag.Where.DataVencimento.Operator = WhereParameter.Operand.Between;
            pag.Where.Historico.Value = "%" + historico + "%";
            pag.Where.Historico.Operator = WhereParameter.Operand.Like;
            if (usuario > 0)
            {
                pag.Where.Usuario.Value = usuario;
                pag.Where.Usuario.Operator = WhereParameter.Operand.Equal;
            }
            if (categoria > 0)
            {
                pag.Where.IdCategoria.Value = categoria;
                pag.Where.IdCategoria.Operator = WhereParameter.Operand.Equal;
            }
            pag.Where.Paga.Value = true;
            pag.Where.Paga.Operator = WhereParameter.Operand.Equal;

            
            pag.ConnectionString = Pagar.DefaultConnectionStringConfig;

            if (pag.Query.Load()) 
            {
                while (!pag.EOF)
                {
                    string textoCategoria = "(S/C)";
                    Categorias cat = new Categorias();
                    cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
                    if (cat.LoadByPrimaryKey(pag.IdCategoria))
                        textoCategoria = cat.Descricao;
                    dsFluxo.Fluxo.AddFluxoRow(pag.DataPagamento, pag.Historico, textoCategoria, pag.ValorPago, "D");
                    pag.MoveNext();
                }
            }

            Receber rec = new Receber();
            rec.Where.DataReceber.BetweenBeginValue = ini;
            rec.Where.DataReceber.BetweenEndValue = fim;
            rec.Where.DataReceber.Operator = WhereParameter.Operand.Between;
            rec.Where.Historico.Value = "%" + historico + "%";
            rec.Where.Historico.Operator = WhereParameter.Operand.Like;
            if (usuario > 0)
            {
                rec.Where.Usuario.Value = usuario;
                rec.Where.Usuario.Operator = WhereParameter.Operand.Equal;
            }
            if (categoria > 0)
            {
                rec.Where.IdCategoria.Value = categoria;
                rec.Where.IdCategoria.Operator = WhereParameter.Operand.Equal;
            }
            rec.Where.Recebido.Value = true;
            rec.Where.Recebido.Operator = WhereParameter.Operand.Equal;

            rec.ConnectionString = Receber.DefaultConnectionStringConfig;

            if (rec.Query.Load())
            {
                while (!rec.EOF)
                {
                    string textoCategoria = "(S/C)";
                    Categorias cat = new Categorias();
                    cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
                    if (cat.LoadByPrimaryKey(rec.IdCategoria))
                        textoCategoria = cat.Descricao;
                    dsFluxo.Fluxo.AddFluxoRow(rec.DataRecebido, rec.Historico, textoCategoria, rec.ValorRecebido, "C");
                    rec.MoveNext();
                }
            }

            if (dsFluxo.Fluxo.Rows.Count == 0)
            {
                lbTotalRecebido.Text = "0,00";
                lbTotalPago.Text = "0,00";
                lbDiferenca.Text = "0,00";
            }
            else
            {
                object objValorRec = dsFluxo.Fluxo.Compute("Sum(Valor)", "CD = 'C'");
                object objValorPag = dsFluxo.Fluxo.Compute("Sum(Valor)", "CD = 'D'");
                float valorRec = 0;
                float valorPag = 0;
                float diferenca = 0;
                if (objValorRec != null)
                {
                    if (float.TryParse(objValorRec.ToString(), out valorRec))
                    {
                        lbTotalRecebido.Text = valorRec.ToString("##,###,###,##0.00");
                    }
                }
                if (objValorPag != null)
                {
                    if (float.TryParse(objValorPag.ToString(), out valorPag))
                    {
                        lbTotalPago.Text = valorPag.ToString("##,###,###,##0.00");
                    }
                }
                diferenca = valorRec - valorPag;
                lbDiferenca.Text = diferenca.ToString("##,###,###,##0.00");
            }
        }

        private void ValoresIniciais()
        {
            cbCategoria.SelectedValue = 0;
            cbUsuario.SelectedValue = Util.UsuarioLogado.Id;
            cbUsuario.Enabled = Util.UsuarioLogado.Admin;
            dtFinVenc.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);
            dtIniVenc.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        }

        private void Atualizar()
        {
            object objUsuario = cbUsuario.SelectedValue;
            int intUsuario = 0;
            if (objUsuario != null) int.TryParse(objUsuario.ToString(), out intUsuario);
            object objCategoria = cbCategoria.SelectedValue;
            int intCateogria = 0;
            if (objCategoria != null) int.TryParse(objCategoria.ToString(), out intCateogria);
            CarregarFluxo(intUsuario, dtIniVenc.Value.Date, dtFinVenc.Value.Date, txHistorico.Text, intCateogria);
        }

        private void fmPagar_Load(object sender, EventArgs e)
        {
            Util.RestauraPosicaoForm(this);
            CarregarListas();
            ValoresIniciais();
            Atualizar();
            fluxoBindingSource.MoveFirst();
        }

        private void btCarregar_Click(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void dtIniVenc_ValueChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void dtFinVenc_ValueChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void txHistorico_TextChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void fmPagar_FormClosing(object sender, FormClosingEventArgs e)
        {
            Util.SalvarPosicaoForm(this);
        }

        private void cbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

    }
}