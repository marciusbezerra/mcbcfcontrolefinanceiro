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
            GetCategorias(txDescricao.Text);
        }

        private void GetCategorias(string descricao)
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
                GetCategorias(txDescricao.Text);
                categoriasBindingSource.Position =
                    categoriasBindingSource.Find("Id", catEd.Registro.Id);
            }
        }

        private void fmCategorias_Load(object sender, EventArgs e)
        {
            GetCategorias(txDescricao.Text);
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
                        GetCategorias(txDescricao.Text);
                    }
                }
            }
        }

        private void btExcluir_Click(object sender, EventArgs e)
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
                        GetCategorias(txDescricao.Text);
                        categoriasBindingSource.RemoveCurrent();
                    }
                }
            }
        }
    }
}