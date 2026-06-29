namespace C__Challenge
{
    partial class RedefinirSenha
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
            this.txtNovaSenha = new System.Windows.Forms.TextBox();
            this.txtConfirmarSenha = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.botaoCancelar = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.lbl_Asterísco_Nova_Senha = new System.Windows.Forms.Label();
            this.lbl_Asterísco_Confirmar_Senha = new System.Windows.Forms.Label();
            this.lbl_MostrarForcaSenha = new System.Windows.Forms.Label();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNovaSenha
            // 
            this.txtNovaSenha.AccessibleDescription = "Caixa de texto";
            this.txtNovaSenha.AccessibleName = "Nova senha ";
            this.txtNovaSenha.Location = new System.Drawing.Point(384, 168);
            this.txtNovaSenha.MaxLength = 20;
            this.txtNovaSenha.Name = "txtNovaSenha";
            this.txtNovaSenha.Size = new System.Drawing.Size(127, 22);
            this.txtNovaSenha.TabIndex = 8;
            this.txtNovaSenha.UseSystemPasswordChar = true;
            this.txtNovaSenha.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.txtNovaSenha.Enter += new System.EventHandler(this.textBox1_Enter);
            this.txtNovaSenha.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNovaSenha_KeyDown);
            this.txtNovaSenha.Leave += new System.EventHandler(this.textBox1_Leave);
            // 
            // txtConfirmarSenha
            // 
            this.txtConfirmarSenha.AccessibleDescription = "Caixa de texto";
            this.txtConfirmarSenha.AccessibleName = "Confirmar senha";
            this.txtConfirmarSenha.Location = new System.Drawing.Point(384, 213);
            this.txtConfirmarSenha.MaxLength = 20;
            this.txtConfirmarSenha.Name = "txtConfirmarSenha";
            this.txtConfirmarSenha.Size = new System.Drawing.Size(127, 22);
            this.txtConfirmarSenha.TabIndex = 9;
            this.txtConfirmarSenha.UseSystemPasswordChar = true;
            this.txtConfirmarSenha.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            this.txtConfirmarSenha.Enter += new System.EventHandler(this.textBox2_Enter);
            this.txtConfirmarSenha.Leave += new System.EventHandler(this.textBox2_Leave);
            // 
            // label1
            // 
            this.label1.AccessibleDescription = "Texto";
            this.label1.AccessibleName = "Nova senha";
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label1.Location = new System.Drawing.Point(271, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nova senha:";
            // 
            // label2
            // 
            this.label2.AccessibleDescription = "Texto";
            this.label2.AccessibleName = "Confirmar senha ";
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label2.Location = new System.Drawing.Point(271, 219);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Confirmar senha:";
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão ";
            this.bt_Confirmar.AccessibleName = "Confirmar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.GhostWhite;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Location = new System.Drawing.Point(419, 357);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 12;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AccessibleDescription = "Título";
            this.label5.AccessibleName = "Redefinir senha";
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(241, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(298, 46);
            this.label5.TabIndex = 18;
            this.label5.Text = "Redefinir senha";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // botaoCancelar
            // 
            this.botaoCancelar.AccessibleDescription = "Botão ";
            this.botaoCancelar.AccessibleName = "Confirmar";
            this.botaoCancelar.BackColor = System.Drawing.Color.White;
            this.botaoCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botaoCancelar.Location = new System.Drawing.Point(194, 357);
            this.botaoCancelar.Name = "botaoCancelar";
            this.botaoCancelar.Size = new System.Drawing.Size(219, 45);
            this.botaoCancelar.TabIndex = 20;
            this.botaoCancelar.Text = "Cancelar";
            this.botaoCancelar.UseVisualStyleBackColor = false;
            this.botaoCancelar.Click += new System.EventHandler(this.button2_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AccessibleDescription = "Botão de seleção";
            this.checkBox1.AccessibleName = "Ver senha";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(549, 168);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(18, 17);
            this.checkBox1.TabIndex = 21;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // lbl_Asterísco_Nova_Senha
            // 
            this.lbl_Asterísco_Nova_Senha.AccessibleDescription = "Asterísco (Nova senha inválida)";
            this.lbl_Asterísco_Nova_Senha.AccessibleName = "Asterísco";
            this.lbl_Asterísco_Nova_Senha.AutoSize = true;
            this.lbl_Asterísco_Nova_Senha.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Asterísco_Nova_Senha.Location = new System.Drawing.Point(516, 168);
            this.lbl_Asterísco_Nova_Senha.Name = "lbl_Asterísco_Nova_Senha";
            this.lbl_Asterísco_Nova_Senha.Size = new System.Drawing.Size(23, 29);
            this.lbl_Asterísco_Nova_Senha.TabIndex = 29;
            this.lbl_Asterísco_Nova_Senha.Text = "*";
            this.lbl_Asterísco_Nova_Senha.Visible = false;
            this.lbl_Asterísco_Nova_Senha.Click += new System.EventHandler(this.lbl_Asterísco_Nova_Senha_Click);
            // 
            // lbl_Asterísco_Confirmar_Senha
            // 
            this.lbl_Asterísco_Confirmar_Senha.AccessibleDescription = "Asterísco (Confirmação de senha inválido)";
            this.lbl_Asterísco_Confirmar_Senha.AccessibleName = "Asterísco";
            this.lbl_Asterísco_Confirmar_Senha.AutoSize = true;
            this.lbl_Asterísco_Confirmar_Senha.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Asterísco_Confirmar_Senha.Location = new System.Drawing.Point(516, 213);
            this.lbl_Asterísco_Confirmar_Senha.Name = "lbl_Asterísco_Confirmar_Senha";
            this.lbl_Asterísco_Confirmar_Senha.Size = new System.Drawing.Size(23, 29);
            this.lbl_Asterísco_Confirmar_Senha.TabIndex = 30;
            this.lbl_Asterísco_Confirmar_Senha.Text = "*";
            this.lbl_Asterísco_Confirmar_Senha.Visible = false;
            // 
            // lbl_MostrarForcaSenha
            // 
            this.lbl_MostrarForcaSenha.AccessibleDescription = "Texto";
            this.lbl_MostrarForcaSenha.AccessibleName = "Nova senha";
            this.lbl_MostrarForcaSenha.AutoSize = true;
            this.lbl_MostrarForcaSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_MostrarForcaSenha.Location = new System.Drawing.Point(621, 171);
            this.lbl_MostrarForcaSenha.Name = "lbl_MostrarForcaSenha";
            this.lbl_MostrarForcaSenha.Size = new System.Drawing.Size(0, 16);
            this.lbl_MostrarForcaSenha.TabIndex = 31;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = global::C__Challenge.Properties.Resources.olho_removebg_preview;
            this.pictureBox10.Location = new System.Drawing.Point(573, 168);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(42, 22);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox10.TabIndex = 28;
            this.pictureBox10.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.AccessibleDescription = "Imagem";
            this.pictureBox1.AccessibleName = "Logo da buon appetito";
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::C__Challenge.Properties.Resources.Brown_Retro_Vintage_Cafe_and_Restaurant_Label_Logo_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(-3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(144, 135);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // RedefinirSenha
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Redefinir senha";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_MostrarForcaSenha);
            this.Controls.Add(this.lbl_Asterísco_Confirmar_Senha);
            this.Controls.Add(this.lbl_Asterísco_Nova_Senha);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.botaoCancelar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtConfirmarSenha);
            this.Controls.Add(this.txtNovaSenha);
            this.Name = "RedefinirSenha";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RedefinirSenha";
            this.Load += new System.EventHandler(this.RedefinirSenha_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtNovaSenha;
        private System.Windows.Forms.TextBox txtConfirmarSenha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button botaoCancelar;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.Label lbl_Asterísco_Nova_Senha;
        private System.Windows.Forms.Label lbl_Asterísco_Confirmar_Senha;
        private System.Windows.Forms.Label lbl_MostrarForcaSenha;
    }
}