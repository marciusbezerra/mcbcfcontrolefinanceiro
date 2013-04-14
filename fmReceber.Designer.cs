namespace MCBCF
{
    partial class fmReceber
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btParcelar = new System.Windows.Forms.Button();
            this.btReceber = new System.Windows.Forms.Button();
            this.btExcluir = new System.Windows.Forms.Button();
            this.btModificar = new System.Windows.Forms.Button();
            this.btIncluir = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbTotalReceber = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.mnParcelas = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnDias = new System.Windows.Forms.ToolStripMenuItem();
            this.mnMeses = new System.Windows.Forms.ToolStripMenuItem();
            this.mnAnos = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbCategoria = new System.Windows.Forms.ComboBox();
            this.categoriasBindingSourcePesquisa = new System.Windows.Forms.BindingSource(this.components);
            this.dsCategorias = new MCBCF.dsCategorias();
            this.cbUsuario = new System.Windows.Forms.ComboBox();
            this.usuariosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsUsuarios = new MCBCF.dsUsuarios();
            this.label9 = new System.Windows.Forms.Label();
            this.btCarregar = new System.Windows.Forms.Button();
            this.txHistorico = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtFinRec = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtIniRec = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grReceber = new System.Windows.Forms.DataGridView();
            this.dataReceberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.historicoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Categoria = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.categoriasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.valorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorRecebidoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receberBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsReceber = new MCBCF.dsReceber();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.mnParcelas.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSourcePesquisa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grReceber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.receberBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsReceber)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btParcelar);
            this.panel2.Controls.Add(this.btReceber);
            this.panel2.Controls.Add(this.btExcluir);
            this.panel2.Controls.Add(this.btModificar);
            this.panel2.Controls.Add(this.btIncluir);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 316);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(743, 66);
            this.panel2.TabIndex = 2;
            // 
            // btParcelar
            // 
            this.btParcelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btParcelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btParcelar.Location = new System.Drawing.Point(367, 3);
            this.btParcelar.Name = "btParcelar";
            this.btParcelar.Size = new System.Drawing.Size(68, 55);
            this.btParcelar.TabIndex = 4;
            this.btParcelar.Text = "Parcelar";
            this.btParcelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btParcelar.UseVisualStyleBackColor = true;
            this.btParcelar.Click += new System.EventHandler(this.btParcelar_Click);
            // 
            // btReceber
            // 
            this.btReceber.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btReceber.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btReceber.Location = new System.Drawing.Point(225, 3);
            this.btReceber.Name = "btReceber";
            this.btReceber.Size = new System.Drawing.Size(136, 55);
            this.btReceber.TabIndex = 3;
            this.btReceber.Text = "Receber selecionado(s)";
            this.btReceber.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btReceber.UseVisualStyleBackColor = true;
            this.btReceber.Click += new System.EventHandler(this.btReceber_Click);
            // 
            // btExcluir
            // 
            this.btExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btExcluir.Image = global::MCBCF.Properties.Resources.delete_32x32;
            this.btExcluir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btExcluir.Location = new System.Drawing.Point(151, 3);
            this.btExcluir.Name = "btExcluir";
            this.btExcluir.Size = new System.Drawing.Size(68, 55);
            this.btExcluir.TabIndex = 2;
            this.btExcluir.Text = "Excluir";
            this.btExcluir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btExcluir.UseVisualStyleBackColor = true;
            this.btExcluir.Click += new System.EventHandler(this.btExcluir_Click);
            // 
            // btModificar
            // 
            this.btModificar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btModificar.Image = global::MCBCF.Properties.Resources.edit_32x32;
            this.btModificar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btModificar.Location = new System.Drawing.Point(77, 3);
            this.btModificar.Name = "btModificar";
            this.btModificar.Size = new System.Drawing.Size(68, 55);
            this.btModificar.TabIndex = 1;
            this.btModificar.Text = "Modificar";
            this.btModificar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btModificar.UseVisualStyleBackColor = true;
            this.btModificar.Click += new System.EventHandler(this.btModificar_Click);
            // 
            // btIncluir
            // 
            this.btIncluir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btIncluir.Image = global::MCBCF.Properties.Resources.add_32x32;
            this.btIncluir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btIncluir.Location = new System.Drawing.Point(3, 3);
            this.btIncluir.Name = "btIncluir";
            this.btIncluir.Size = new System.Drawing.Size(68, 55);
            this.btIncluir.TabIndex = 0;
            this.btIncluir.Text = "Incluir";
            this.btIncluir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btIncluir.UseVisualStyleBackColor = true;
            this.btIncluir.Click += new System.EventHandler(this.btIncluir_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbTotalReceber);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 289);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(743, 27);
            this.panel3.TabIndex = 3;
            // 
            // lbTotalReceber
            // 
            this.lbTotalReceber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTotalReceber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalReceber.Location = new System.Drawing.Point(625, 0);
            this.lbTotalReceber.Name = "lbTotalReceber";
            this.lbTotalReceber.Size = new System.Drawing.Size(109, 20);
            this.lbTotalReceber.TabIndex = 9;
            this.lbTotalReceber.Text = "0,00";
            this.lbTotalReceber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(568, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Total:";
            // 
            // mnParcelas
            // 
            this.mnParcelas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnDias,
            this.mnMeses,
            this.mnAnos});
            this.mnParcelas.Name = "mnParcelas";
            this.mnParcelas.Size = new System.Drawing.Size(108, 70);
            // 
            // mnDias
            // 
            this.mnDias.Name = "mnDias";
            this.mnDias.Size = new System.Drawing.Size(107, 22);
            this.mnDias.Tag = "1";
            this.mnDias.Text = "Dias";
            this.mnDias.Click += new System.EventHandler(this.mnMeses_Click);
            // 
            // mnMeses
            // 
            this.mnMeses.Name = "mnMeses";
            this.mnMeses.Size = new System.Drawing.Size(107, 22);
            this.mnMeses.Tag = "2";
            this.mnMeses.Text = "Meses";
            this.mnMeses.Click += new System.EventHandler(this.mnMeses_Click);
            // 
            // mnAnos
            // 
            this.mnAnos.Name = "mnAnos";
            this.mnAnos.Size = new System.Drawing.Size(107, 22);
            this.mnAnos.Tag = "3";
            this.mnAnos.Text = "Anos";
            this.mnAnos.Click += new System.EventHandler(this.mnMeses_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cbCategoria);
            this.groupBox1.Controls.Add(this.cbUsuario);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.btCarregar);
            this.groupBox1.Controls.Add(this.txHistorico);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtFinRec);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtIniRec);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(743, 65);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pesquisa";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(422, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Categoria:";
            // 
            // cbCategoria
            // 
            this.cbCategoria.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbCategoria.DataSource = this.categoriasBindingSourcePesquisa;
            this.cbCategoria.DisplayMember = "Descricao";
            this.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbCategoria.FormattingEnabled = true;
            this.cbCategoria.Location = new System.Drawing.Point(483, 36);
            this.cbCategoria.Name = "cbCategoria";
            this.cbCategoria.Size = new System.Drawing.Size(173, 21);
            this.cbCategoria.TabIndex = 4;
            this.cbCategoria.ValueMember = "Id";
            this.cbCategoria.SelectedIndexChanged += new System.EventHandler(this.cbCategoria_SelectedIndexChanged);
            // 
            // categoriasBindingSourcePesquisa
            // 
            this.categoriasBindingSourcePesquisa.DataMember = "Categorias";
            this.categoriasBindingSourcePesquisa.DataSource = this.dsCategorias;
            this.categoriasBindingSourcePesquisa.Sort = "Descricao";
            // 
            // dsCategorias
            // 
            this.dsCategorias.DataSetName = "dsCategorias";
            this.dsCategorias.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cbUsuario
            // 
            this.cbUsuario.DataSource = this.usuariosBindingSource;
            this.cbUsuario.DisplayMember = "Usuario";
            this.cbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbUsuario.FormattingEnabled = true;
            this.cbUsuario.Location = new System.Drawing.Point(383, 10);
            this.cbUsuario.Name = "cbUsuario";
            this.cbUsuario.Size = new System.Drawing.Size(273, 21);
            this.cbUsuario.TabIndex = 2;
            this.cbUsuario.ValueMember = "Id";
            this.cbUsuario.SelectedIndexChanged += new System.EventHandler(this.cbUsuario_SelectedIndexChanged);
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
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(335, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Usuário:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btCarregar
            // 
            this.btCarregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btCarregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCarregar.Location = new System.Drawing.Point(662, 35);
            this.btCarregar.Name = "btCarregar";
            this.btCarregar.Size = new System.Drawing.Size(75, 23);
            this.btCarregar.TabIndex = 5;
            this.btCarregar.Text = "Carregar";
            this.btCarregar.UseVisualStyleBackColor = true;
            this.btCarregar.Click += new System.EventHandler(this.btCarregar_Click);
            // 
            // txHistorico
            // 
            this.txHistorico.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txHistorico.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txHistorico.Location = new System.Drawing.Point(84, 37);
            this.txHistorico.Name = "txHistorico";
            this.txHistorico.Size = new System.Drawing.Size(332, 20);
            this.txHistorico.TabIndex = 3;
            this.txHistorico.TextChanged += new System.EventHandler(this.txHistorico_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Histórico:";
            // 
            // dtFinRec
            // 
            this.dtFinRec.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFinRec.Location = new System.Drawing.Point(223, 11);
            this.dtFinRec.Name = "dtFinRec";
            this.dtFinRec.Size = new System.Drawing.Size(105, 20);
            this.dtFinRec.TabIndex = 1;
            this.dtFinRec.ValueChanged += new System.EventHandler(this.dtFinRec_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(195, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "até";
            // 
            // dtIniRec
            // 
            this.dtIniRec.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIniRec.Location = new System.Drawing.Point(84, 11);
            this.dtIniRec.Name = "dtIniRec";
            this.dtIniRec.Size = new System.Drawing.Size(105, 20);
            this.dtIniRec.TabIndex = 0;
            this.dtIniRec.ValueChanged += new System.EventHandler(this.dtIniRec_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "A Receber";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grReceber);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 65);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(743, 224);
            this.panel1.TabIndex = 1;
            // 
            // grReceber
            // 
            this.grReceber.AllowUserToAddRows = false;
            this.grReceber.AllowUserToDeleteRows = false;
            this.grReceber.AllowUserToOrderColumns = true;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.grReceber.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.grReceber.AutoGenerateColumns = false;
            this.grReceber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grReceber.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grReceber.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grReceber.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataReceberDataGridViewTextBoxColumn,
            this.historicoDataGridViewTextBoxColumn,
            this.Categoria,
            this.valorDataGridViewTextBoxColumn,
            this.valorRecebidoDataGridViewTextBoxColumn});
            this.grReceber.DataSource = this.receberBindingSource;
            this.grReceber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grReceber.Location = new System.Drawing.Point(0, 0);
            this.grReceber.Name = "grReceber";
            this.grReceber.ReadOnly = true;
            this.grReceber.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grReceber.Size = new System.Drawing.Size(743, 224);
            this.grReceber.TabIndex = 0;
            this.grReceber.DoubleClick += new System.EventHandler(this.grReceber_DoubleClick);
            // 
            // dataReceberDataGridViewTextBoxColumn
            // 
            this.dataReceberDataGridViewTextBoxColumn.DataPropertyName = "DataReceber";
            this.dataReceberDataGridViewTextBoxColumn.HeaderText = "A Receber";
            this.dataReceberDataGridViewTextBoxColumn.Name = "dataReceberDataGridViewTextBoxColumn";
            this.dataReceberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // historicoDataGridViewTextBoxColumn
            // 
            this.historicoDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.historicoDataGridViewTextBoxColumn.DataPropertyName = "Historico";
            this.historicoDataGridViewTextBoxColumn.HeaderText = "Histórico";
            this.historicoDataGridViewTextBoxColumn.Name = "historicoDataGridViewTextBoxColumn";
            this.historicoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Categoria
            // 
            this.Categoria.DataPropertyName = "IdCategoria";
            this.Categoria.DataSource = this.categoriasBindingSource;
            this.Categoria.DisplayMember = "Descricao";
            this.Categoria.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.Categoria.HeaderText = "Categoria";
            this.Categoria.Name = "Categoria";
            this.Categoria.ReadOnly = true;
            this.Categoria.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Categoria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Categoria.ValueMember = "Id";
            this.Categoria.Width = 200;
            // 
            // categoriasBindingSource
            // 
            this.categoriasBindingSource.DataMember = "Categorias";
            this.categoriasBindingSource.DataSource = this.dsCategorias;
            // 
            // valorDataGridViewTextBoxColumn
            // 
            this.valorDataGridViewTextBoxColumn.DataPropertyName = "Valor";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = "0";
            this.valorDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.valorDataGridViewTextBoxColumn.HeaderText = "Valor";
            this.valorDataGridViewTextBoxColumn.Name = "valorDataGridViewTextBoxColumn";
            this.valorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valorRecebidoDataGridViewTextBoxColumn
            // 
            this.valorRecebidoDataGridViewTextBoxColumn.DataPropertyName = "ValorRecebido";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = "0";
            this.valorRecebidoDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.valorRecebidoDataGridViewTextBoxColumn.HeaderText = "Recebido";
            this.valorRecebidoDataGridViewTextBoxColumn.Name = "valorRecebidoDataGridViewTextBoxColumn";
            this.valorRecebidoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receberBindingSource
            // 
            this.receberBindingSource.DataMember = "Receber";
            this.receberBindingSource.DataSource = this.dsReceber;
            // 
            // dsReceber
            // 
            this.dsReceber.DataSetName = "dsReceber";
            this.dsReceber.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // fmReceber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(743, 382);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Name = "fmReceber";
            this.Text = "Contas a Receber";
            this.Load += new System.EventHandler(this.fmReceber_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.fmReceber_FormClosing);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.mnParcelas.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSourcePesquisa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grReceber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.receberBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsReceber)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbTotalReceber;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btParcelar;
        private System.Windows.Forms.Button btReceber;
        private System.Windows.Forms.Button btExcluir;
        private System.Windows.Forms.Button btModificar;
        private System.Windows.Forms.Button btIncluir;
        private System.Windows.Forms.ContextMenuStrip mnParcelas;
        private System.Windows.Forms.ToolStripMenuItem mnDias;
        private System.Windows.Forms.ToolStripMenuItem mnMeses;
        private System.Windows.Forms.ToolStripMenuItem mnAnos;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btCarregar;
        private System.Windows.Forms.TextBox txHistorico;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtFinRec;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtIniRec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView grReceber;
        private System.Windows.Forms.BindingSource usuariosBindingSource;
        private dsUsuarios dsUsuarios;
        private System.Windows.Forms.ComboBox cbUsuario;
        private System.Windows.Forms.Label label9;
        private dsCategorias dsCategorias;
        private System.Windows.Forms.BindingSource categoriasBindingSourcePesquisa;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbCategoria;
        private dsReceber dsReceber;
        private System.Windows.Forms.BindingSource receberBindingSource;
        private System.Windows.Forms.BindingSource categoriasBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataReceberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn historicoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn Categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorRecebidoDataGridViewTextBoxColumn;
    }
}