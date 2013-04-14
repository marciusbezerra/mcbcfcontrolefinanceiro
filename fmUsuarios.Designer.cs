namespace MCBCF
{
    partial class fmUsuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grCategorias = new System.Windows.Forms.DataGridView();
            this.usuarioDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adminDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.usuariosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsUsuarios = new MCBCF.dsUsuarios();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btDescredenciar = new System.Windows.Forms.Button();
            this.btAlterar = new System.Windows.Forms.Button();
            this.btCredenciar = new System.Windows.Forms.Button();
            this.usuariosTableAdapter = new MCBCF.dsUsuariosTableAdapters.UsuariosTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.grCategorias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grCategorias
            // 
            this.grCategorias.AllowUserToAddRows = false;
            this.grCategorias.AllowUserToDeleteRows = false;
            this.grCategorias.AllowUserToOrderColumns = true;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.grCategorias.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.grCategorias.AutoGenerateColumns = false;
            this.grCategorias.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grCategorias.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grCategorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grCategorias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.usuarioDataGridViewTextBoxColumn,
            this.adminDataGridViewCheckBoxColumn});
            this.grCategorias.DataSource = this.usuariosBindingSource;
            this.grCategorias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grCategorias.Location = new System.Drawing.Point(0, 0);
            this.grCategorias.Name = "grCategorias";
            this.grCategorias.ReadOnly = true;
            this.grCategorias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grCategorias.Size = new System.Drawing.Size(307, 330);
            this.grCategorias.TabIndex = 3;
            this.grCategorias.DoubleClick += new System.EventHandler(this.grCategorias_DoubleClick);
            // 
            // usuarioDataGridViewTextBoxColumn
            // 
            this.usuarioDataGridViewTextBoxColumn.DataPropertyName = "Usuario";
            this.usuarioDataGridViewTextBoxColumn.Frozen = true;
            this.usuarioDataGridViewTextBoxColumn.HeaderText = "Nome Login";
            this.usuarioDataGridViewTextBoxColumn.Name = "usuarioDataGridViewTextBoxColumn";
            this.usuarioDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // adminDataGridViewCheckBoxColumn
            // 
            this.adminDataGridViewCheckBoxColumn.DataPropertyName = "Admin";
            this.adminDataGridViewCheckBoxColumn.HeaderText = "Administração";
            this.adminDataGridViewCheckBoxColumn.Name = "adminDataGridViewCheckBoxColumn";
            this.adminDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // usuariosBindingSource
            // 
            this.usuariosBindingSource.DataMember = "Usuarios";
            this.usuariosBindingSource.DataSource = this.dsUsuarios;
            this.usuariosBindingSource.PositionChanged += new System.EventHandler(this.usuariosBindingSource_PositionChanged);
            // 
            // dsUsuarios
            // 
            this.dsUsuarios.DataSetName = "dsUsuarios";
            this.dsUsuarios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btDescredenciar);
            this.panel1.Controls.Add(this.btAlterar);
            this.panel1.Controls.Add(this.btCredenciar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 268);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(307, 62);
            this.panel1.TabIndex = 4;
            // 
            // btDescredenciar
            // 
            this.btDescredenciar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btDescredenciar.Image = global::MCBCF.Properties.Resources.delete_user_32x32;
            this.btDescredenciar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btDescredenciar.Location = new System.Drawing.Point(210, 3);
            this.btDescredenciar.Name = "btDescredenciar";
            this.btDescredenciar.Size = new System.Drawing.Size(89, 55);
            this.btDescredenciar.TabIndex = 2;
            this.btDescredenciar.Text = "Descredenciar";
            this.btDescredenciar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btDescredenciar.UseVisualStyleBackColor = true;
            this.btDescredenciar.Click += new System.EventHandler(this.btDescredenciar_Click);
            // 
            // btAlterar
            // 
            this.btAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btAlterar.Image = global::MCBCF.Properties.Resources.group_of_users_32x32;
            this.btAlterar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btAlterar.Location = new System.Drawing.Point(84, 3);
            this.btAlterar.Name = "btAlterar";
            this.btAlterar.Size = new System.Drawing.Size(120, 55);
            this.btAlterar.TabIndex = 1;
            this.btAlterar.Text = "Alterar dados / senha";
            this.btAlterar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btAlterar.UseVisualStyleBackColor = true;
            this.btAlterar.Click += new System.EventHandler(this.btAlterar_Click);
            // 
            // btCredenciar
            // 
            this.btCredenciar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCredenciar.Image = global::MCBCF.Properties.Resources.add_user_32x32;
            this.btCredenciar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCredenciar.Location = new System.Drawing.Point(3, 3);
            this.btCredenciar.Name = "btCredenciar";
            this.btCredenciar.Size = new System.Drawing.Size(75, 55);
            this.btCredenciar.TabIndex = 0;
            this.btCredenciar.Text = "Credenciar";
            this.btCredenciar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCredenciar.UseVisualStyleBackColor = true;
            this.btCredenciar.Click += new System.EventHandler(this.btCredenciar_Click);
            // 
            // usuariosTableAdapter
            // 
            this.usuariosTableAdapter.ClearBeforeFill = true;
            // 
            // fmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 330);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grCategorias);
            this.Name = "fmUsuarios";
            this.Text = "Usuários";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.fmUsuarios_FormClosing);
            this.Load += new System.EventHandler(this.fmUsuarios_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grCategorias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grCategorias;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btDescredenciar;
        private System.Windows.Forms.Button btAlterar;
        private System.Windows.Forms.Button btCredenciar;
        private dsUsuarios dsUsuarios;
        private System.Windows.Forms.BindingSource usuariosBindingSource;
        private MCBCF.dsUsuariosTableAdapters.UsuariosTableAdapter usuariosTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn usuarioDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn adminDataGridViewCheckBoxColumn;


    }
}