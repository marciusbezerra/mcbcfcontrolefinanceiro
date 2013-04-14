using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MyGeneration.dOOdads;
using MCBCF.Dados;

namespace MCBCF
{
    public partial class fmCategorias : Form
    {
        public fmCategorias()
        {
            InitializeComponent();
        }

        private dsCategorias.CategoriasRow CategoriasCurrentRow()
        {
            DataRowView RowView = (DataRowView)categoriasBindingSource.Current;
            if (RowView != null)
                return (dsCategorias.CategoriasRow)RowView.Row;
            return null;

        }

        private void btCarregar_Click(object sender, EventArgs e)
        {
            dsCategorias.Clear();
            Atualizar();
        }

        private void Atualizar()
        {
            CarregarCategorias(txDescricao.Text);
        }

        private void CarregarCategorias(string descricao)
        {
            Categorias cat = new Categorias();
            cat.Where.Descricao.Value = "%" + descricao + "%";
            cat.Where.Descricao.Operator = WhereParameter.Operand.Like;
            cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
            dsCategorias.Categorias.Load(cat.Query.ReturnReader(), LoadOption.OverwriteChanges);
        }

        private void btIncluir_Click(object sender, EventArgs e)
        {
            fmCategoriasEd catEd = new fmCategoriasEd();
            catEd.Registro = null;
            if (catEd.ShowDialog(this) == DialogResult.OK)
            {
                Atualizar();
                categoriasBindingSource.Position =
                    categoriasBindingSource.Find("Id", catEd.Registro.Id);
            }
        }

        private void fmCategorias_Load(object sender, EventArgs e)
        {
            Util.RestauraPosicaoForm(this);
            Atualizar();
            categoriasBindingSource.MoveFirst();
        }

        private void btModificar_Click(object sender, EventArgs e)
        {
            dsCategorias.CategoriasRow catRow = CategoriasCurrentRow();
            if (catRow != null)
            {
                fmCategoriasEd catEd = new fmCategoriasEd();
                Categorias cat = new Categorias();
                cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
                if (cat.LoadByPrimaryKey(catRow.Id))
                {
                    catEd.Registro = cat;
                    if (catEd.ShowDialog(this) == DialogResult.OK)
                    {
                        Atualizar();
                    }
                }
            }
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                dsCategorias.CategoriasRow catRow = CategoriasCurrentRow();
                if (catRow != null)
                {
                    if (Util.ConfirmaSim("Excluir o registro selecinado?"))
                    {
                        Categorias cat = new Categorias();
                        cat.ConnectionString = Categorias.DefaultConnectionStringConfig;
                        if (cat.LoadByPrimaryKey(catRow.Id))
                        {
                            cat.MarkAsDeleted();
                            cat.Save();
                            Atualizar();
                            categoriasBindingSource.RemoveCurrent();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void grCategorias_DoubleClick(object sender, EventArgs e)
        {
            if (btModificar.Enabled) btModificar_Click(sender, e);
        }

        private void txDescricao_TextChanged(object sender, EventArgs e)
        {
            dsCategorias.Clear();
            Atualizar();
        }

        private void fmCategorias_FormClosing(object sender, FormClosingEventArgs e)
        {
            Util.SalvarPosicaoForm(this);
        }
    }
}