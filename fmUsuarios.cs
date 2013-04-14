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
    public partial class fmUsuarios : Form
    {
        public fmUsuarios()
        {
            InitializeComponent();
        }

        private dsUsuarios.UsuariosRow UsuariosCurrentRow()
        {
            DataRowView RowView = (DataRowView)usuariosBindingSource.Current;
            return (dsUsuarios.UsuariosRow)RowView.Row;
        }

        private void GetUsuarios()
        {
            Usuarios usu = new Usuarios();
            usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
            dsUsuarios.Usuarios.Load(usu.Query.ReturnReader(), LoadOption.OverwriteChanges);
        }

        private void fmUsuarios_Load(object sender, EventArgs e)
        {
            Util.RestauraPosicaoForm(this);
            GetUsuarios();
            usuariosBindingSource.MoveFirst();
        }

        private void btCredenciar_Click(object sender, EventArgs e)
        {
            fmUsuariosEd usuEd = new fmUsuariosEd();
            usuEd.Registro = null;
            if (usuEd.ShowDialog() == DialogResult.OK)
            {
                GetUsuarios();
                usuariosBindingSource.Position =
                    usuariosBindingSource.Find("Id", usuEd.Registro.Id);
            }
        }

        private void btAlterar_Click(object sender, EventArgs e)
        {
            dsUsuarios.UsuariosRow usuRow = UsuariosCurrentRow();
            if (usuRow != null)
            {
                fmUsuariosEd usuEd = new fmUsuariosEd();
                Usuarios usu = new Usuarios();
                usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
                if (usu.LoadByPrimaryKey(usuRow.Id))
                {
                    usuEd.Registro = usu;
                    if (usuEd.ShowDialog() == DialogResult.OK)
                    {
                        GetUsuarios();
                    }
                }
            }
        }

        private void btDescredenciar_Click(object sender, EventArgs e)
        {
            try
            {
                dsUsuarios.UsuariosRow usuRow = UsuariosCurrentRow();
                if (usuRow != null)
                {
                    if (Util.ConfirmaSim("Deseja DESCREDENCIAR o usuário selecinado? Isso irá apagá-lo permanentemente do sistema."))
                    {
                        Usuarios usu = new Usuarios();
                        usu.ConnectionString = Usuarios.DefaultConnectionStringConfig;
                        if (usu.LoadByPrimaryKey(usuRow.Id))
                        {
                            usu.MarkAsDeleted();
                            usu.Save();
                            GetUsuarios();
                            usuariosBindingSource.RemoveCurrent();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void usuariosBindingSource_PositionChanged(object sender, EventArgs e)
        {
            if (Util.UsuarioLogado.Admin)
            {
                btCredenciar.Enabled = true;
                btAlterar.Enabled = true;
                btDescredenciar.Enabled = true;
            }
            else
            {
                btCredenciar.Enabled = false;
                btDescredenciar.Enabled = false;
                btAlterar.Enabled = false;
                dsUsuarios.UsuariosRow usuRow = UsuariosCurrentRow();
                if ((usuRow != null) && (usuRow.Id == Util.UsuarioLogado.Id))
                {
                    btAlterar.Enabled = true;
                }
            }
        }

        private void grCategorias_DoubleClick(object sender, EventArgs e)
        {
            if (btAlterar.Enabled) btAlterar_Click(sender, e);
        }

        private void fmUsuarios_FormClosing(object sender, FormClosingEventArgs e)
        {
            Util.SalvarPosicaoForm(this);
        }
    }
}