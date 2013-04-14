namespace MCBCF
{
    partial class fmPagar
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btParcelar = new System.Windows.Forms.Button();
            this.btQuitar = new System.Windows.Forms.Button();
            this.btExcluir = new System.Windows.Forms.Button();
            this.btModificar = new System.Windows.Forms.Button();
            this.btIncluir = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbTotalPago = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbTotalValor = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.mnParcelas = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnDias = new System.Windows.Forms.ToolStripMenuItem();
            this.mnMeses = new System.Windows.Forms.ToolStripMenuItem();
            this.mnAnos = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbUsuario = new System.Windows.Forms.ComboBox();
            this.usuariosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsUsuarios = new MCBCF.dsUsuarios();
            this.label9 = new System.Windows.Forms.Label();
            this.btCarregar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbCategoria = new System.Windows.Forms.ComboBox();
            this.categoriasBindingSourcePesquisa = new System.Windows.Forms.BindingSource(this.components);
            this.dsCategorias = new MCBCF.dsCategorias();
            this.txHistorico = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtFinVenc = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtIniVenc = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grPagar = new System.Windows.Forms.DataGridView();
            this.dataVencimentoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.historicoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Categoria = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.categoriasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.valorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorPagoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pagarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsPagar = new MCBCF.dsPagar();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.mnParcelas.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSourcePesquisa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grPagar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pagarBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPagar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btParcelar);
            this.panel2.Controls.Add(this.btQuitar);
            this.panel2.Controls.Add(this.btExcluir);
            this.panel2.Controls.Add(this.btModificar);
            this.panel2.Controls.Add(this.btIncluir);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 342);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(744, 65);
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
            // btQuitar
            // 
            this.btQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btQuitar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btQuitar.Location = new System.Drawing.Point(225, 3);
            this.btQuitar.Name = "btQuitar";
            this.btQuitar.Size = new System.Drawing.Size(136, 55);
            this.btQuitar.TabIndex = 3;
            this.btQuitar.Text = "Quitar selecionado(s)";
            this.btQuitar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btQuitar.UseVisualStyleBackColor = true;
            this.btQuitar.Click += new System.EventHandler(this.btQuitar_Click);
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
            this.panel3.Controls.Add(this.lbTotalPago);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.lbTotalValor);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 315);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(744, 27);
            this.panel3.TabIndex = 3;
            // 
            // lbTotalPago
            // 
            this.lbTotalPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTotalPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPago.Location = new System.Drawing.Point(609, 0);
            this.lbTotalPago.Name = "lbTotalPago";
            this.lbTotalPago.Size = new System.Drawing.Size(123, 20);
            this.lbTotalPago.TabIndex = 11;
            this.lbTotalPago.Text = "0,00";
            this.lbTotalPago.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(553, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 20);
            this.label7.TabIndex = 10;
            this.label7.Text = "Pago:";
            // 
            // lbTotalValor
            // 
            this.lbTotalValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTotalValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalValor.Location = new System.Drawing.Point(416, 0);
            this.lbTotalValor.Name = "lbTotalValor";
            this.lbTotalValor.Size = new System.Drawing.Size(123, 20);
            this.lbTotalValor.TabIndex = 9;
            this.lbTotalValor.Text = "0,00";
            this.lbTotalValor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(360, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Valor:";
            // 
            // mnParcelas
            // 
            this.mnParcelas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnDias,
            this.mnMeses,
            this.mnAnos});
            this.mnParcelas.Name = "mnParcelas";
            this.mnParcelas.Size = new System.Drawing.Size(116, 70);
            // 
            // mnDias
            // 
            this.mnDias.Name = "mnDias";
            this.mnDias.Size = new System.Drawing.Size(115, 22);
            this.mnDias.Text = "Dias";
            // 
            // mnMeses
            // 
            this.mnMeses.Name = "mnMeses";
            this.mnMeses.Size = new System.Drawing.Size(115, 22);
            this.mnMeses.Text = "Meses";
            // 
            // mnAnos
            // 
            this.mnAnos.Name = "mnAnos";
            this.mnAnos.Size = new System.Drawing.Size(115, 22);
            this.mnAnos.Text = "Anos";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbUsuario);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.btCarregar);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cbCategoria);
            this.groupBox1.Controls.Add(this.txHistorico);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtFinVenc);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtIniVenc);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(744, 68);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pesquisa";
            // 
            // cbUsuario
            // 
            this.cbUsuario.DataSource = this.usuariosBindingSource;
            this.cbUsuario.DisplayMember = "Usuario";
            this.cbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbUsuario.FormattingEnabled = true;
            this.cbUsuario.Location = new System.Drawing.Point(378, 11);
            this.cbUsuario.Name = "cbUsuario";
            this.cbUsuario.Size = new System.Drawing.Size(273, 21);
            this.cbUsuario.TabIndex = 18;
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
            this.label9.Location = new System.Drawing.Point(330, 14);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "Usuário:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btCarregar
            // 
            this.btCarregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btCarregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCarregar.Location = new System.Drawing.Point(657, 35);
            this.btCarregar.Name = "btCarregar";
            this.btCarregar.Size = new System.Drawing.Size(75, 23);
            this.btCarregar.TabIndex = 17;
            this.btCarregar.Text = "Carregar";
            this.btCarregar.UseVisualStyleBackColor = true;
            this.btCarregar.Click += new System.EventHandler(this.btCarregar_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(417, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 16;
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
            this.cbCategoria.Location = new System.Drawing.Point(478, 36);
            this.cbCategoria.Name = "cbCategoria";
            this.cbCategoria.Size = new System.Drawing.Size(173, 21);
            this.cbCategoria.TabIndex = 15;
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
            // txHistorico
            // 
            this.txHistorico.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txHistorico.Location = new System.Drawing.Point(84, 37);
            this.txHistorico.Name = "txHistorico";
            this.txHistorico.Size = new System.Drawing.Size(327, 20);
            this.txHistorico.TabIndex = 14;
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
            // dtFinVenc
            // 
            this.dtFinVenc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFinVenc.Location = new System.Drawing.Point(223, 11);
            this.dtFinVenc.Name = "dtFinVenc";
            this.dtFinVenc.Size = new System.Drawing.Size(105, 20);
            this.dtFinVenc.TabIndex = 12;
            this.dtFinVenc.ValueChanged += new System.EventHandler(this.dtFinVenc_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(195, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "até";
            // 
            // dtIniVenc
            // 
            this.dtIniVenc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIniVenc.Location = new System.Drawing.Point(84, 11);
            this.dtIniVenc.Name = "dtIniVenc";
            this.dtIniVenc.Size = new System.Drawing.Size(105, 20);
            this.dtIniVenc.TabIndex = 10;
            this.dtIniVenc.ValueChanged += new System.EventHandler(this.dtIniVenc_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Vencimento";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grPagar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 68);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(744, 247);
            this.panel1.TabIndex = 6;
            // 
            // grPagar
            // 
            this.grPagar.AllowUserToAddRows = false;
            this.grPagar.AllowUserToDeleteRows = false;
            this.grPagar.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.grPagar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grPagar.AutoGenerateColumns = false;
            this.grPagar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grPagar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grPagar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grPagar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataVencimentoDataGridViewTextBoxColumn,
            this.historicoDataGridViewTextBoxColumn,
            this.Categoria,
            this.valorDataGridViewTextBoxColumn,
            this.valorPagoDataGridViewTextBoxColumn});
            this.grPagar.DataSource = this.pagarBindingSource;
            this.grPagar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grPagar.Location = new System.Drawing.Point(0, 0);
            this.grPagar.Name = "grPagar";
            this.grPagar.ReadOnly = true;
            this.grPagar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grPagar.Size = new System.Drawing.Size(744, 247);
            this.grPagar.TabIndex = 2;
            // 
            // dataVencimentoDataGridViewTextBoxColumn
            // 
            this.dataVencimentoDataGridViewTextBoxColumn.DataPropertyName = "DataVencimento";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataVencimentoDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataVencimentoDataGridViewTextBoxColumn.HeaderText = "Dt. Venc.";
            this.dataVencimentoDataGridViewTextBoxColumn.Name = "dataVencimentoDataGridViewTextBoxColumn";
            this.dataVencimentoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // historicoDataGridViewTextBoxColumn
            // 
            this.historicoDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.historicoDataGridViewTextBoxColumn.DataPropertyName = "Historico";
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.historicoDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            this.valorDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.valorDataGridViewTextBoxColumn.HeaderText = "Valor";
            this.valorDataGridViewTextBoxColumn.Name = "valorDataGridViewTextBoxColumn";
            this.valorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valorPagoDataGridViewTextBoxColumn
            // 
            this.valorPagoDataGridViewTextBoxColumn.DataPropertyName = "ValorPago";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            this.valorPagoDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.valorPagoDataGridViewTextBoxColumn.HeaderText = "Vlr. Pago";
            this.valorPagoDataGridViewTextBoxColumn.Name = "valorPagoDataGridViewTextBoxColumn";
            this.valorPagoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // pagarBindingSource
            // 
            this.pagarBindingSource.DataMember = "Pagar";
            this.pagarBindingSource.DataSource = this.dsPagar;
            // 
            // dsPagar
            // 
            this.dsPagar.DataSetName = "dsPagar";
            this.dsPagar.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // fmPagar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 407);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Name = "fmPagar";
            this.Text = "Contas a Pagar";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.fmPagar_FormClosing);
            this.Load += new System.EventHandler(this.fmPagar_Load);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.mnParcelas.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsUsuarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSourcePesquisa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCategorias)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grPagar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pagarBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPagar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbTotalValor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btParcelar;
        private System.Windows.Forms.Button btQuitar;
        private System.Windows.Forms.Button btExcluir;
        private System.Windows.Forms.Button btModificar;
        private System.Windows.Forms.Button btIncluir;
        private System.Windows.Forms.ContextMenuStrip mnParcelas;
        private System.Windows.Forms.ToolStripMenuItem mnDias;
        private System.Windows.Forms.ToolStripMenuItem mnMeses;
        private System.Windows.Forms.ToolStripMenuItem mnAnos;
        private System.Windows.Forms.Label lbTotalPago;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btCarregar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbCategoria;
        private System.Windows.Forms.TextBox txHistorico;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtFinVenc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtIniVenc;
        private System.Windows.Forms.Label label1;
        private dsPagar dsPagar;
        private System.Windows.Forms.BindingSource pagarBindingSource;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView grPagar;
        private dsCategorias dsCategorias;
        private System.Windows.Forms.BindingSource categoriasBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataVencimentoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn historicoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn Categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorPagoDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource categoriasBindingSourcePesquisa;
        private System.Windows.Forms.ComboBox cbUsuario;
        private System.Windows.Forms.Label label9;
        private dsUsuarios dsUsuarios;
        private System.Windows.Forms.BindingSource usuariosBindingSource;
    }
}