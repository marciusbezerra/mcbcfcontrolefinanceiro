namespace MCBCF
{
    partial class fmReceberEd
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btCancelar = new System.Windows.Forms.Button();
            this.btSalvar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtReceber = new System.Windows.Forms.DateTimePicker();
            this.txHistorico = new System.Windows.Forms.TextBox();
            this.nuValor = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nuValorRecebido = new System.Windows.Forms.NumericUpDown();
            this.dtRecebido = new System.Windows.Forms.DateTimePicker();
            this.ckRecebido = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbId = new System.Windows.Forms.Label();
            this.ttDicas = new System.Windows.Forms.ToolTip(this.components);
            this.dsCategorias = new MCBCF.dsCategorias();
            this.categoriasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cbCategoria = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.usuariosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsUsuarios = new MCBCF.dsUsuarios();
            this.cbUsuario = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuValor)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuValorRecebido)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btCancelar);
            this.panel1.Controls.Add(this.btSalvar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 248);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(403, 63);
            this.panel1.TabIndex = 6;
            // 
            // btCancelar
            // 
            this.btCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCancelar.Image = global::MCBCF.Properties.Resources.close_32x32;
            this.btCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCancelar.Location = new System.Drawing.Point(78, 3);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(68, 55);
            this.btCancelar.TabIndex = 1;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // btSalvar
            // 
            this.btSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btSalvar.Image = global::MCBCF.Properties.Resources.accept_32x32;
            this.btSalvar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btSalvar.Location = new System.Drawing.Point(4, 3);
            this.btSalvar.Name = "btSalvar";
            this.btSalvar.Size = new System.Drawing.Size(68, 55);
            this.btSalvar.TabIndex = 0;
            this.btSalvar.Text = "Salvar";
            this.btSalvar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btSalvar.UseVisualStyleBackColor = true;
            this.btSalvar.Click += new System.EventHandler(this.btSalvar_Click);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Data a Receber:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Histórico:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(12, 133);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 15);
            this.label5.TabIndex = 5;
            this.label5.Text = "Valor:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtReceber
            // 
            this.dtReceber.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtReceber.Location = new System.Drawing.Point(119, 55);
            this.dtReceber.Name = "dtReceber";
            this.dtReceber.Size = new System.Drawing.Size(96, 20);
            this.dtReceber.TabIndex = 1;
            // 
            // txHistorico
            // 
            this.txHistorico.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txHistorico.Location = new System.Drawing.Point(119, 79);
            this.txHistorico.Name = "txHistorico";
            this.txHistorico.Size = new System.Drawing.Size(274, 20);
            this.txHistorico.TabIndex = 2;
            this.txHistorico.Enter += new System.EventHandler(this.Seleciona);
            // 
            // nuValor
            // 
            this.nuValor.DecimalPlaces = 2;
            this.nuValor.Location = new System.Drawing.Point(119, 128);
            this.nuValor.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nuValor.Name = "nuValor";
            this.nuValor.Size = new System.Drawing.Size(120, 20);
            this.nuValor.TabIndex = 4;
            this.nuValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nuValor.Enter += new System.EventHandler(this.Seleciona);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.nuValorRecebido);
            this.groupBox1.Controls.Add(this.dtRecebido);
            this.groupBox1.Controls.Add(this.ckRecebido);
            this.groupBox1.Location = new System.Drawing.Point(4, 151);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(281, 72);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(19, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 17;
            this.label7.Text = "Valor Recebido:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(9, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 13);
            this.label6.TabIndex = 16;
            this.label6.Text = "Data Recebimento:";
            // 
            // nuValorRecebido
            // 
            this.nuValorRecebido.DecimalPlaces = 2;
            this.nuValorRecebido.Location = new System.Drawing.Point(115, 43);
            this.nuValorRecebido.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nuValorRecebido.Name = "nuValorRecebido";
            this.nuValorRecebido.Size = new System.Drawing.Size(117, 20);
            this.nuValorRecebido.TabIndex = 1;
            this.nuValorRecebido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nuValorRecebido.Enter += new System.EventHandler(this.Seleciona);
            // 
            // dtRecebido
            // 
            this.dtRecebido.Checked = false;
            this.dtRecebido.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRecebido.Location = new System.Drawing.Point(115, 17);
            this.dtRecebido.Name = "dtRecebido";
            this.dtRecebido.ShowCheckBox = true;
            this.dtRecebido.Size = new System.Drawing.Size(117, 20);
            this.dtRecebido.TabIndex = 0;
            // 
            // ckRecebido
            // 
            this.ckRecebido.AutoSize = true;
            this.ckRecebido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckRecebido.Location = new System.Drawing.Point(6, 0);
            this.ckRecebido.Name = "ckRecebido";
            this.ckRecebido.Size = new System.Drawing.Size(83, 17);
            this.ckRecebido.TabIndex = 13;
            this.ckRecebido.Text = "Já Recebido";
            this.ckRecebido.UseVisualStyleBackColor = true;
            this.ckRecebido.CheckedChanged += new System.EventHandler(this.ckRecebido_CheckedChanged);
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(12, 13);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "Id:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbId
            // 
            this.lbId.AutoSize = true;
            this.lbId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbId.Location = new System.Drawing.Point(119, 14);
            this.lbId.Name = "lbId";
            this.lbId.Size = new System.Drawing.Size(14, 13);
            this.lbId.TabIndex = 14;
            this.lbId.Text = "0";
            // 
            // ttDicas
            // 
            this.ttDicas.IsBalloon = true;
            // 
            // dsCategorias
            // 
            this.dsCategorias.DataSetName = "dsCategorias";
            this.dsCategorias.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // categoriasBindingSource
            // 
            this.categoriasBindingSource.DataMember = "Categorias";
            this.categoriasBindingSource.DataSource = this.dsCategorias;
            this.categoriasBindingSource.Sort = "Descricao";
            // 
            // cbCategoria
            // 
            this.cbCategoria.DataSource = this.categoriasBindingSource;
            this.cbCategoria.DisplayMember = "Descricao";
            this.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbCategoria.FormattingEnabled = true;
            this.cbCategoria.Location = new System.Drawing.Point(120, 101);
            this.cbCategoria.Name = "cbCategoria";
            this.cbCategoria.Size = new System.Drawing.Size(273, 21);
            this.cbCategoria.TabIndex = 3;
            this.cbCategoria.ValueMember = "Id";
            this.cbCategoria.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbCategoria_KeyDown);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(13, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 15);
            this.label4.TabIndex = 15;
            this.label4.Text = "Categoria:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // usuariosBindingSource
            // 
            this.usuariosBindingSource.DataMember = "Usuarios";
            this.usuariosBindingSource.DataSource = this.dsUsuarios;
            // 
            // dsUsuarios
            // 
            this.dsUsuarios.DataSetName = "dsUsuarios";
            this.dsUsuarios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cbUsuario
            // 
            this.cbUsuario.DataSource = this.usuariosBindingSource;
            this.cbUsuario.DisplayMember = "Usuario";
            this.cbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbUsuario.FormattingEnabled = true;
            this.cbUsuario.Location = new System.Drawing.Point(118, 30);
            this.cbUsuario.Name = "cbUsuario";
            this.cbUsuario.Size = new System.Drawing.Size(273, 21);
            this.cbUsuario.TabIndex = 0;
            this.cbUsuario.ValueMember = "Id";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(11, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 15);
            this.label1.TabIndex = 18;
            this.label1.Text = "Usuário:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // fmReceberEd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 311);
            this.Controls.Add(this.cbUsuario);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbCategoria);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbId);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.nuValor);
            this.Controls.Add(this.txHistorico);
            this.Controls.Add(this.dtReceber);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fmReceberEd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Contas a Receber - Incluir / Modificar";
            this.Load += new System.EventHandler(this.fmReceberEd_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nuValor)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuValorRecebido)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtReceber;
        private System.Windows.Forms.TextBox txHistorico;
        private System.Windows.Forms.NumericUpDown nuValor;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nuValorRecebido;
        private System.Windows.Forms.DateTimePicker dtRecebido;
        private System.Windows.Forms.CheckBox ckRecebido;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Button btSalvar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbId;
        private System.Windows.Forms.ToolTip ttDicas;
        private dsCategorias dsCategorias;
        private System.Windows.Forms.BindingSource categoriasBindingSource;
        private System.Windows.Forms.ComboBox cbCategoria;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.BindingSource usuariosBindingSource;
        private dsUsuarios dsUsuarios;
        private System.Windows.Forms.ComboBox cbUsuario;
        private System.Windows.Forms.Label label1;
    }
}