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
    public partial class fmReceber : Form
    {
        public fmReceber()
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

        private void CarregarReceber(int usuario, DateTime iniRec, DateTime fimRec, string historico, int categoria)
        {
            Receber rec = new Receber();
            rec.Where.DataReceber.BetweenBeginValue = iniRec;
            rec.Where.DataReceber.BetweenEndValue = fimRec;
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
            rec.Where.Recebido.Value = false;
            rec.Where.Recebido.Operator = WhereParameter.Operand.Equal;

            dsReceber.Clear();
            rec.ConnectionString = Receber.DefaultConnectionStringConfig;
            dsReceber.Receber.Load(rec.Query.ReturnReader(), LoadOption.OverwriteChanges);
            if (dsReceber.Receber.Rows.Count == 0)
            {
                lbTotalReceber.Text = "0,00";
            }
            else
            {
                object objValor = dsReceber.Receber.Compute("Sum(Valor)", "");
                if (objValor != null)
                {
                    float Valor;
                    if (float.TryParse(objValor.ToString(), out Valor))
                    {
                        lbTotalReceber.Text = Valor.ToString("##,###,###,##0.00");
                    }
                }
            }
        }

        private void ValoresIniciais()
        {
            cbCategoria.SelectedValue = 0;
            cbUsuario.SelectedValue = Util.UsuarioLogado.Id;
            cbUsuario.Enabled = Util.UsuarioLogado.Admin;
            dtFinRec.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);
            dtIniRec.Value = new DateTime(DateTime.Now.Year, 1, 1);
        }

        private void Atualizar()
        {
            object objUsuario = cbUsuario.SelectedValue;
            int intUsuario = 0;
            if (objUsuario != null) int.TryParse(objUsuario.ToString(), out intUsuario);
            object objCategoria = cbCategoria.SelectedValue;
            int intCateogria = 0;
            if (objCategoria != null) int.TryParse(objCategoria.ToString(), out intCateogria);
            CarregarReceber(intUsuario, dtIniRec.Value.Date, dtFinRec.Value.Date, txHistorico.Text, intCateogria);
        }

        private dsReceber.ReceberRow ReceberCurrentRow()
        {
            DataRowView RowView = (DataRowView)receberBindingSource.Current;
            if (RowView != null)
                return (dsReceber.ReceberRow)RowView.Row;
            return null;
        }

        private void btIncluir_Click(object sender, EventArgs e)
        {
            fmReceberEd recEd;
            do
            {
                recEd = new fmReceberEd();
                recEd.Registro = null;
                if (recEd.ShowDialog() == DialogResult.OK)
                {
                    CarregarListas();
                    Atualizar();
                    receberBindingSource.Position =
                        receberBindingSource.Find("Id", recEd.Registro.Id);
                    continue;
                }
                else
                    break;

            } while (true);
        }

        private void fmReceber_Load(object sender, EventArgs e)
        {
            Util.RestauraPosicaoForm(this);
            CarregarListas();
            ValoresIniciais();
            Atualizar();
            receberBindingSource.MoveFirst();
        }

        private void btModificar_Click(object sender, EventArgs e)
        {
            dsReceber.ReceberRow recRow = ReceberCurrentRow();
            if (recRow != null)
            {
                fmReceberEd recEd = new fmReceberEd();
                Receber rec = new Receber();
                rec.ConnectionString = Receber.DefaultConnectionStringConfig;
                if (rec.LoadByPrimaryKey(recRow.Id))
                {
                    recEd.Registro = rec;
                    if (recEd.ShowDialog() == DialogResult.OK)
                    {
                        CarregarListas();
                        Atualizar();
                        receberBindingSource.Position =
                        receberBindingSource.Find("Id", recEd.Registro.Id);
                    }
                }
            }
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                dsReceber.ReceberRow recRow = ReceberCurrentRow();
                if (recRow != null)
                {
                    if (Util.ConfirmaSim("Excluir o registro selecinado?"))
                    {
                        Receber rec = new Receber();
                        rec.ConnectionString = Receber.DefaultConnectionStringConfig;
                        if (rec.LoadByPrimaryKey(recRow.Id))
                        {
                            rec.MarkAsDeleted();
                            rec.Save();
                            receberBindingSource.RemoveCurrent();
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

        private void dtIniRec_ValueChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void dtFinRec_ValueChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void cbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void txHistorico_TextChanged(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void btCarregar_Click(object sender, EventArgs e)
        {
            Atualizar();
        }

        private void grReceber_DoubleClick(object sender, EventArgs e)
        {
            if (btModificar.Enabled) btModificar_Click(sender, e);
        }

        private void fmReceber_FormClosing(object sender, FormClosingEventArgs e)
        {
            Util.SalvarPosicaoForm(this);
        }

        private void btReceber_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in grReceber.SelectedRows)
            {
                dsReceber.ReceberRow recRow = (dsReceber.ReceberRow)((DataRowView)row.DataBoundItem).Row;
                if (recRow != null)
                {
                    fmReceberConta receber = new fmReceberConta();
                    Receber rec = new Receber();
                    rec.ConnectionString = Receber.DefaultConnectionStringConfig;
                    if (rec.LoadByPrimaryKey(recRow.Id))
                    {
                        receber.Registro = rec;
                        receber.ShowDialog();
                    }
                }
            }
            Atualizar();
        }

        private void mnMeses_Click(object sender, EventArgs e)
        {
            dsReceber.ReceberRow recRow = ReceberCurrentRow();
            if (recRow != null)
            {
                Receber rec = new Receber();
                rec.ConnectionString = Receber.DefaultConnectionStringConfig;
                if (rec.LoadByPrimaryKey(recRow.Id))
                {
                    int numParc = 0;
                    DateTime dataIni = rec.DataReceber;
                    fmReceberParcelas recParcelas;
                    do
                    {
                        recParcelas = new fmReceberParcelas();
                        numParc += 1;
                        recParcelas.NumParcela = numParc + 1;
                        switch (int.Parse(((ToolStripMenuItem)sender).Tag.ToString()))
                        {
                            case 1:
                                recParcelas.DataReceber = dataIni.AddDays(numParc);
                                break;
                            case 2:
                                recParcelas.DataReceber = dataIni.AddMonths(numParc);
                                break;
                            case 3:
                                recParcelas.DataReceber = dataIni.AddYears(numParc);
                                break;
                            default:
                                recParcelas.DataReceber = dataIni.AddMonths(numParc);
                                break;
                        }
                        recParcelas.Registro = null;
                        recParcelas.RegistroBase = rec;
                        if (recParcelas.ShowDialog() == DialogResult.OK)
                        {
                            Atualizar();
                            receberBindingSource.Position =
                                receberBindingSource.Find("Id", recParcelas.Registro.Id);
                            continue;
                        }
                        else
                            break;

                    } while (true);
                    Atualizar();
                    receberBindingSource.Position =
                        receberBindingSource.Find("Id", rec.Id);
                }
            }
        }
    }
}