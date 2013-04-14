namespace MCBCF
{
    partial class fmQuitarConta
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nuValorPago = new System.Windows.Forms.NumericUpDown();
            this.dtPagamento = new System.Windows.Forms.DateTimePicker();
            this.btCanelar = new System.Windows.Forms.Button();
            this.btQuitar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuValorPago)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btCanelar);
            this.panel1.Controls.Add(this.btQuitar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(269, 60);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(16, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Data Pagamento:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(16, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Valor Pago:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nuValorPago
            // 
            this.nuValorPago.DecimalPlaces = 2;
            this.nuValorPago.Location = new System.Drawing.Point(122, 41);
            this.nuValorPago.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nuValorPago.Name = "nuValorPago";
            this.nuValorPago.Size = new System.Drawing.Size(120, 20);
            this.nuValorPago.TabIndex = 13;
            this.nuValorPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nuValorPago.Enter += new System.EventHandler(this.Seleciona);
            // 
            // dtPagamento
            // 
            this.dtPagamento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtPagamento.Location = new System.Drawing.Point(122, 6);
            this.dtPagamento.Name = "dtPagamento";
            this.dtPagamento.Size = new System.Drawing.Size(120, 20);
            this.dtPagamento.TabIndex = 12;
            // 
            // btCanelar
            // 
            this.btCanelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btCanelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCanelar.Image = global::MCBCF.Properties.Resources.close_32x32;
            this.btCanelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCanelar.Location = new System.Drawing.Point(77, 3);
            this.btCanelar.Name = "btCanelar";
            this.btCanelar.Size = new System.Drawing.Size(68, 55);
            this.btCanelar.TabIndex = 3;
            this.btCanelar.Text = "Cancelar";
            this.btCanelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCanelar.UseVisualStyleBackColor = true;
            this.btCanelar.Click += new System.EventHandler(this.btCanelar_Click);
            // 
            // btQuitar
            // 
            this.btQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btQuitar.Image = global::MCBCF.Properties.Resources.accept_32x32;
            this.btQuitar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btQuitar.Location = new System.Drawing.Point(3, 3);
            this.btQuitar.Name = "btQuitar";
            this.btQuitar.Size = new System.Drawing.Size(68, 55);
            this.btQuitar.TabIndex = 2;
            this.btQuitar.Text = "Quitar!";
            this.btQuitar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btQuitar.UseVisualStyleBackColor = true;
            this.btQuitar.Click += new System.EventHandler(this.btQuitar_Click);
            // 
            // fmQuitarConta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btCanelar;
            this.ClientSize = new System.Drawing.Size(269, 136);
            this.Controls.Add(this.nuValorPago);
            this.Controls.Add(this.dtPagamento);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fmQuitarConta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quitar Conta";
            this.Load += new System.EventHandler(this.fmQuitarConta_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nuValorPago)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nuValorPago;
        private System.Windows.Forms.DateTimePicker dtPagamento;
        private System.Windows.Forms.Button btCanelar;
        private System.Windows.Forms.Button btQuitar;
    }
}