namespace MCBCF
{
    partial class fmLogin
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
            this.txLogin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txSenha = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbTentativas = new System.Windows.Forms.Label();
            this.btEntrar = new System.Windows.Forms.Button();
            this.btSair = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txLogin
            // 
            this.txLogin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txLogin.Location = new System.Drawing.Point(70, 24);
            this.txLogin.Name = "txLogin";
            this.txLogin.Size = new System.Drawing.Size(207, 20);
            this.txLogin.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(70, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Login:";
            // 
            // txSenha
            // 
            this.txSenha.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txSenha.Location = new System.Drawing.Point(70, 64);
            this.txSenha.Name = "txSenha";
            this.txSenha.PasswordChar = '*';
            this.txSenha.Size = new System.Drawing.Size(207, 20);
            this.txSenha.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(70, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Senha:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btSair);
            this.panel1.Controls.Add(this.btEntrar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 117);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(288, 62);
            this.panel1.TabIndex = 7;
            // 
            // lbTentativas
            // 
            this.lbTentativas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbTentativas.Location = new System.Drawing.Point(0, 97);
            this.lbTentativas.Name = "lbTentativas";
            this.lbTentativas.Size = new System.Drawing.Size(288, 20);
            this.lbTentativas.TabIndex = 8;
            this.lbTentativas.Text = "Informe seu login e senha";
            this.lbTentativas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btEntrar
            // 
            this.btEntrar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btEntrar.Image = global::MCBCF.Properties.Resources.accept_32x32;
            this.btEntrar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btEntrar.Location = new System.Drawing.Point(68, 3);
            this.btEntrar.Name = "btEntrar";
            this.btEntrar.Size = new System.Drawing.Size(68, 55);
            this.btEntrar.TabIndex = 0;
            this.btEntrar.Text = "Entrar";
            this.btEntrar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btEntrar.UseVisualStyleBackColor = true;
            this.btEntrar.Click += new System.EventHandler(this.btEntrar_Click);
            // 
            // btSair
            // 
            this.btSair.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btSair.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btSair.Image = global::MCBCF.Properties.Resources.close_32x32;
            this.btSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btSair.Location = new System.Drawing.Point(142, 3);
            this.btSair.Name = "btSair";
            this.btSair.Size = new System.Drawing.Size(68, 55);
            this.btSair.TabIndex = 1;
            this.btSair.Text = "Sair";
            this.btSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btSair.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MCBCF.Properties.Resources.key_48x48;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 49);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // fmLogin
            // 
            this.AcceptButton = this.btEntrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btSair;
            this.ClientSize = new System.Drawing.Size(288, 179);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbTentativas);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txSenha);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txLogin);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "fmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.fmLogin_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txLogin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txSenha;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btSair;
        private System.Windows.Forms.Button btEntrar;
        private System.Windows.Forms.Label lbTentativas;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}