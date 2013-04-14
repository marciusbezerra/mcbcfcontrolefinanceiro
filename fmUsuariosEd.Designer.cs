namespace MCBCF
{
    partial class fmUsuariosEd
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
            this.label2 = new System.Windows.Forms.Label();
            this.txLogin = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btCancelar = new System.Windows.Forms.Button();
            this.btCredenciar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbId = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txSenhaComfirmacao = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txSenhaNova = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txSenhaAtual = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ckAdm = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Login:";
            // 
            // txLogin
            // 
            this.txLogin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txLogin.Location = new System.Drawing.Point(12, 48);
            this.txLogin.Name = "txLogin";
            this.txLogin.Size = new System.Drawing.Size(207, 20);
            this.txLogin.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btCancelar);
            this.panel1.Controls.Add(this.btCredenciar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 296);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(368, 63);
            this.panel1.TabIndex = 3;
            // 
            // btCancelar
            // 
            this.btCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCancelar.Image = global::MCBCF.Properties.Resources.close_32x32;
            this.btCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCancelar.Location = new System.Drawing.Point(84, 3);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(75, 55);
            this.btCancelar.TabIndex = 1;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // btCredenciar
            // 
            this.btCredenciar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCredenciar.Image = global::MCBCF.Properties.Resources.accept_32x32;
            this.btCredenciar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btCredenciar.Location = new System.Drawing.Point(3, 3);
            this.btCredenciar.Name = "btCredenciar";
            this.btCredenciar.Size = new System.Drawing.Size(75, 55);
            this.btCredenciar.TabIndex = 0;
            this.btCredenciar.Text = "Gredenciar";
            this.btCredenciar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btCredenciar.UseVisualStyleBackColor = true;
            this.btCredenciar.Click += new System.EventHandler(this.btCredenciar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Id:";
            // 
            // lbId
            // 
            this.lbId.AutoSize = true;
            this.lbId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbId.Location = new System.Drawing.Point(34, 9);
            this.lbId.Name = "lbId";
            this.lbId.Size = new System.Drawing.Size(14, 13);
            this.lbId.TabIndex = 3;
            this.lbId.Text = "0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txSenhaComfirmacao);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txSenhaNova);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txSenhaAtual);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(12, 139);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(344, 143);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Senhas...";
            // 
            // txSenhaComfirmacao
            // 
            this.txSenhaComfirmacao.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txSenhaComfirmacao.Location = new System.Drawing.Point(9, 112);
            this.txSenhaComfirmacao.Name = "txSenhaComfirmacao";
            this.txSenhaComfirmacao.PasswordChar = '*';
            this.txSenhaComfirmacao.Size = new System.Drawing.Size(198, 20);
            this.txSenhaComfirmacao.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Confirmação:";
            // 
            // txSenhaNova
            // 
            this.txSenhaNova.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txSenhaNova.Location = new System.Drawing.Point(9, 73);
            this.txSenhaNova.Name = "txSenhaNova";
            this.txSenhaNova.PasswordChar = '*';
            this.txSenhaNova.Size = new System.Drawing.Size(198, 20);
            this.txSenhaNova.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 57);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Nova:";
            // 
            // txSenhaAtual
            // 
            this.txSenhaAtual.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txSenhaAtual.Location = new System.Drawing.Point(9, 34);
            this.txSenhaAtual.Name = "txSenhaAtual";
            this.txSenhaAtual.PasswordChar = '*';
            this.txSenhaAtual.Size = new System.Drawing.Size(198, 20);
            this.txSenhaAtual.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Atual:";
            // 
            // ckAdm
            // 
            this.ckAdm.AutoSize = true;
            this.ckAdm.Location = new System.Drawing.Point(12, 74);
            this.ckAdm.Name = "ckAdm";
            this.ckAdm.Size = new System.Drawing.Size(92, 17);
            this.ckAdm.TabIndex = 1;
            this.ckAdm.Text = "Administração";
            this.ckAdm.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(15, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(390, 36);
            this.label6.TabIndex = 7;
            this.label6.Text = "Usuários da Administração podem visualizar e modificar dados de outros usuários, " +
                "assim como credenciar e descredenciar usuários";
            // 
            // fmUsuariosEd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 359);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ckAdm);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbId);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txLogin);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fmUsuariosEd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Usuários - Incluir / Modificar";
            this.Load += new System.EventHandler(this.fmUsuariosEd_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txLogin;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Button btCredenciar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbId;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txSenhaComfirmacao;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txSenhaNova;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txSenhaAtual;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ckAdm;
        private System.Windows.Forms.Label label6;
    }
}