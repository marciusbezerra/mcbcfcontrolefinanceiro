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
    public partial class fmPagar : Form
    {
        public fmPagar()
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

        private void CarregarPagar(int usuario, DateTime iniVenc, DateTime fimVenc, string historico, int categoria)
        {
            Pagar pag = new Pagar();
            pag.Where.DataVencimento.BetweenBeginValue = iniVenc;
            pag.Where.DataVencimento.BetweenEndValue = fimVenc;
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
            pag.Where.Paga.Value = false;
            pag.Where.Paga.Operator = WhereParameter.Operand.Equal;

            dsPagar.Clear();
            pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
            dsPagar.Pagar.Load(pag.Query.ReturnReader(), LoadOption.OverwriteChanges);
            if (dsPagar.Pagar.Rows.Count == 0)
            {
                lbTotalValor.Text = "0,00";
            }
            else
            {
                object objValor = dsPagar.Pagar.Compute("Sum(Valor)", "");
                if (objValor != null)
                {
                    float Valor;
                    if (float.TryParse(objValor.ToString(), out Valor))
                    {
                        lbTotalValor.Text = Valor.ToString("##,###,###,##0.00");
                    }
                }
            }
        }

        private void ValoresIniciais()
        {
            cbCategoria.SelectedValue = 0;
            cbUsuario.SelectedValue = Util.UsuarioLogado.Id;
            cbUsuario.Enabled = Util.UsuarioLogado.Admin;
            dtFinVenc.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);
            dtIniVenc.Value = new DateTime(DateTime.Now.Year, 1, 1);
        }

        private void Atualizar()
        {
            object objUsuario = cbUsuario.SelectedValue;
            int intUsuario = 0;
            if (objUsuario != null) int.TryParse(objUsuario.ToString(), out intUsuario);
            object objCategoria = cbCategoria.SelectedValue;
            int intCateogria = 0;
            if (objCategoria != null) int.TryParse(objCategoria.ToString(), out intCateogria);
            CarregarPagar(intUsuario, dtIniVenc.Value.Date, dtFinVenc.Value.Date, txHistorico.Text, intCateogria);
        }

        private dsPagar.PagarRow PagarCurrentRow()
        {
            DataRowView RowView = (DataRowView)pagarBindingSource.Current;
            if (RowView != null)
                return (dsPagar.PagarRow)RowView.Row;
            return null;
        }

        private void btIncluir_Click(object sender, EventArgs e)
        {
            fmPagarEd pagEd;
            do
            {
                pagEd = new fmPagarEd();
                pagEd.Registro = null;
                if (pagEd.ShowDialog() == DialogResult.OK)
                {
                    CarregarListas();
                    Atualizar();
                    pagarBindingSource.Position =
                        pagarBindingSource.Find("Id", pagEd.Registro.Id);
                    continue;
                }
                else
                    break;

            } while (true);
        }

        private void fmPagar_Load(object sender, EventArgs e)
        {
            Util.RestauraPosicaoForm(this);
            CarregarListas();
            ValoresIniciais();
            Atualizar();
            pagarBindingSource.MoveFirst();
        }

        private void btModificar_Click(object sender, EventArgs e)
        {
            dsPagar.PagarRow pagRow = PagarCurrentRow();
            if (pagRow != null)
            {
                fmPagarEd pagEd = new fmPagarEd();
                Pagar pag = new Pagar();
                pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
                if (pag.LoadByPrimaryKey(pagRow.Id))
                {
                    pagEd.Registro = pag;
                    if (pagEd.ShowDialog() == DialogResult.OK)
                    {
                        CarregarListas();
                        Atualizar();
                        pagarBindingSource.Position =
                        pagarBindingSource.Find("Id", pagEd.Registro.Id);
                    }
                }
            }
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                dsPagar.PagarRow pagRow = PagarCurrentRow();
                if (pagRow != null)
                {
                    if (Util.ConfirmaSim("Excluir o registro selecinado?"))
                    {
                        Pagar pag = new Pagar();
                        pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
                        if (pag.LoadByPrimaryKey(pagRow.Id))
                        {
                            pag.MarkAsDeleted();
                            pag.Save();
                            pagarBindingSource.RemoveCurrent();
                            Atualizar();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void btParcelar_Click(object sender, EventArgs e)
        {
            mnParcelas.Show(btParcelar, 0, btParcelar.Height);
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

        private void btQuitar_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in grPagar.SelectedRows)
            {
                dsPagar.PagarRow pagRow = (dsPagar.PagarRow)((DataRowView)row.DataBoundItem).Row;
                if (pagRow != null)
                {
                    fmQuitarConta quitar = new fmQuitarConta();
                    Pagar pag = new Pagar();
                    pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
                    if (pag.LoadByPrimaryKey(pagRow.Id))
                    {
                        quitar.Registro = pag;
                        quitar.ShowDialog();
                    }
                }
            }
            Atualizar();
        }

        private void cbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void mnMeses_Click(object sender, EventArgs e)
        {
            dsPagar.PagarRow pagRow = PagarCurrentRow();
            if (pagRow != null)
            {
                Pagar pag = new Pagar();
                pag.ConnectionString = Pagar.DefaultConnectionStringConfig;
                if (pag.LoadByPrimaryKey(pagRow.Id))
                {
                    int numParc = 0;
                    DateTime dataIni = pag.DataVencimento;
                    fmPagarParcelas pagParcelas;
                    do
                    {
                        pagParcelas = new fmPagarParcelas();
                        numParc += 1;
                        pagParcelas.NumParcela = numParc + 1;
                        switch (int.Parse(((ToolStripMenuItem)sender).Tag.ToString()))
                        {
                            case 1:
                                pagParcelas.DataVencimento = dataIni.AddDays(numParc);
                                break;
                            case 2:
                                pagParcelas.DataVencimento = dataIni.AddMonths(numParc);
                                break;
                            case 3:
                                pagParcelas.DataVencimento = dataIni.AddYears(numParc);
                                break;
                            default:
                                pagParcelas.DataVencimento = dataIni.AddMonths(numParc);
                                break;
                        }
                        pagParcelas.Registro = null;
                        pagParcelas.RegistroBase = pag;
                        if (pagParcelas.ShowDialog() == DialogResult.OK)
                        {
                            Atualizar();
                            pagarBindingSource.Position =
                                pagarBindingSource.Find("Id", pagParcelas.Registro.Id);
                            continue;
                        }
                        else
                            break;

                    } while (true);
                    pag.Historico += " (PARCELADO)";
                    pag.Save();
                    Atualizar();
                    pagarBindingSource.Position =
                        pagarBindingSource.Find("Id", pag.Id);
                }
            }
        }

        private void grPagar_DoubleClick(object sender, EventArgs e)
        {
            if (btModificar.Enabled) btModificar_Click(sender, e);
        }
    }
}