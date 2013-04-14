namespace MCBCF
{
    partial class fmReceberConta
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
            this.btCancelar = new System.Windows.Forms.Button();
            this.btReceber = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nuValorRecebido = new System.Windows.Forms.NumericUpDown();
            this.dtRecebido = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuValorRecebido)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btCancelar);
            this.panel1.Controls.Add(this.btReceber);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(269, 61);
            this.panel1.TabIndex = 2;
            // 
            // btCancelar
            // 
            this.btCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCancelar.Image = global::MCBCF.Properties.Resources.close_32x32;
            this.btCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCancelar.Location = new System.Drawing.Point(77, 3);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(68, 55);
            this.btCancelar.TabIndex = 1;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // btReceber
            // 
            this.btReceber.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btReceber.Image = global::MCBCF.Properties.Resources.accept_32x32;
            this.btReceber.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btReceber.Location = new System.Drawing.Point(3, 3);
            this.btReceber.Name = "btReceber";
            this.btReceber.Size = new System.Drawing.Size(68, 55);
            this.btReceber.TabIndex = 0;
            this.btReceber.Text = "Receber!";
            this.btReceber.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btReceber.UseVisualStyleBackColor = true;
            this.btReceber.Click += new System.EventHandler(this.btReceber_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(16, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Data a Receber:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(16, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Valor Recebido:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nuValorRecebido
            // 
            this.nuValorRecebido.DecimalPlaces = 2;
            this.nuValorRecebido.Location = new System.Drawing.Point(122, 41);
            this.nuValorRecebido.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nuValorRecebido.Name = "nuValorRecebido";
            this.nuValorRecebido.Size = new System.Drawing.Size(120, 20);
            this.nuValorRecebido.TabIndex = 1;
            this.nuValorRecebido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nuValorRecebido.Enter += new System.EventHandler(this.Seleciona);
            // 
            // dtRecebido
            // 
            this.dtRecebido.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRecebido.Location = new System.Drawing.Point(122, 6);
            this.dtRecebido.Name = "dtRecebido";
            this.dtRecebido.Size = new System.Drawing.Size(120, 20);
            this.dtRecebido.TabIndex = 0;
            // 
            // fmReceberConta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(269, 133);
            this.Controls.Add(this.nuValorRecebido);
            this.Controls.Add(this.dtRecebido);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fmReceberConta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receber Conta";
            this.Load += new System.EventHandler(this.fmReceberConta_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nuValorRecebido)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nuValorRecebido;
        private System.Windows.Forms.DateTimePicker dtRecebido;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Button btReceber;
    }
}