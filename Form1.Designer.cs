namespace C__Challenge
{
    partial class Login
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.Bt_Confirmar = new System.Windows.Forms.Button();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbl_Senha = new System.Windows.Forms.Label();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.labelEsqueceuSenha = new System.Windows.Forms.Label();
            this.labelCadastro = new System.Windows.Forms.Label();
            this.botaoVerSenha = new System.Windows.Forms.CheckBox();
            this.lbl_EmailInválido = new System.Windows.Forms.Label();
            this.lbl_SenhaInválida = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // Bt_Confirmar
            // 
            this.Bt_Confirmar.AccessibleDescription = "Botão";
            this.Bt_Confirmar.AccessibleName = "Confirmar";
            this.Bt_Confirmar.AutoSize = true;
            this.Bt_Confirmar.BackColor = System.Drawing.Color.GhostWhite;
            this.Bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Bt_Confirmar.Enabled = false;
            this.Bt_Confirmar.Location = new System.Drawing.Point(92, 404);
            this.Bt_Confirmar.Name = "Bt_Confirmar";
            this.Bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.Bt_Confirmar.TabIndex = 7;
            this.Bt_Confirmar.Text = "Confirmar";
            this.Bt_Confirmar.UseVisualStyleBackColor = false;
            this.Bt_Confirmar.Click += new System.EventHandler(this.bt_Confirmar_Click);
            // 
            // lbl_Email
            // 
            this.lbl_Email.AccessibleDescription = "Texto";
            this.lbl_Email.AccessibleName = "Email";
            this.lbl_Email.AutoSize = true;
            this.lbl_Email.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Email.Location = new System.Drawing.Point(42, 230);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(44, 16);
            this.lbl_Email.TabIndex = 1;
            this.lbl_Email.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.AccessibleDescription = "caixa de texto";
            this.txtEmail.AccessibleName = "Email";
            this.txtEmail.Location = new System.Drawing.Point(92, 224);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(270, 22);
            this.txtEmail.TabIndex = 2;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.textBox1_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.textBox1_Leave);
            // 
            // lbl_Senha
            // 
            this.lbl_Senha.AccessibleDescription = "Texto";
            this.lbl_Senha.AccessibleName = "Senha";
            this.lbl_Senha.AutoSize = true;
            this.lbl_Senha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Senha.Location = new System.Drawing.Point(42, 284);
            this.lbl_Senha.Name = "lbl_Senha";
            this.lbl_Senha.Size = new System.Drawing.Size(49, 16);
            this.lbl_Senha.TabIndex = 3;
            this.lbl_Senha.Text = "Senha:";
            // 
            // txtSenha
            // 
            this.txtSenha.AccessibleDescription = "Caixa de texto";
            this.txtSenha.AccessibleName = "Senha";
            this.txtSenha.Location = new System.Drawing.Point(92, 281);
            this.txtSenha.MaxLength = 20;
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Size = new System.Drawing.Size(100, 22);
            this.txtSenha.TabIndex = 3;
            this.txtSenha.UseSystemPasswordChar = true;
            this.txtSenha.TextChanged += new System.EventHandler(this.txtSenha_TextChanged);
            this.txtSenha.Enter += new System.EventHandler(this.textBox2_Enter);
            this.txtSenha.Leave += new System.EventHandler(this.textBox2_Leave);
            // 
            // labelEsqueceuSenha
            // 
            this.labelEsqueceuSenha.AccessibleDescription = "Botão";
            this.labelEsqueceuSenha.AccessibleName = "Esqueceu a senha?";
            this.labelEsqueceuSenha.AutoSize = true;
            this.labelEsqueceuSenha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelEsqueceuSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEsqueceuSenha.Location = new System.Drawing.Point(34, 373);
            this.labelEsqueceuSenha.Name = "labelEsqueceuSenha";
            this.labelEsqueceuSenha.Size = new System.Drawing.Size(143, 16);
            this.labelEsqueceuSenha.TabIndex = 6;
            this.labelEsqueceuSenha.Text = "Esqueceu a senha?";
            this.labelEsqueceuSenha.Click += new System.EventHandler(this.label3_Click);
            this.labelEsqueceuSenha.MouseEnter += new System.EventHandler(this.labelEsqueceuSenha_MouseEnter);
            this.labelEsqueceuSenha.MouseLeave += new System.EventHandler(this.labelEsqueceuSenha_MouseLeave);
            // 
            // labelCadastro
            // 
            this.labelCadastro.AccessibleDescription = "Botão";
            this.labelCadastro.AccessibleName = "Cadastre-se";
            this.labelCadastro.AutoSize = true;
            this.labelCadastro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCadastro.Location = new System.Drawing.Point(34, 346);
            this.labelCadastro.Name = "labelCadastro";
            this.labelCadastro.Size = new System.Drawing.Size(92, 16);
            this.labelCadastro.TabIndex = 5;
            this.labelCadastro.Text = "Cadastre-se";
            this.labelCadastro.Click += new System.EventHandler(this.label4_Click);
            this.labelCadastro.MouseEnter += new System.EventHandler(this.labelCadastro_MouseEnter);
            this.labelCadastro.MouseLeave += new System.EventHandler(this.labelCadastro_MouseLeave);
            // 
            // botaoVerSenha
            // 
            this.botaoVerSenha.AccessibleDescription = "Botão de seleção";
            this.botaoVerSenha.AccessibleName = "Ver senha";
            this.botaoVerSenha.AutoSize = true;
            this.botaoVerSenha.Location = new System.Drawing.Point(207, 283);
            this.botaoVerSenha.Name = "botaoVerSenha";
            this.botaoVerSenha.Size = new System.Drawing.Size(18, 17);
            this.botaoVerSenha.TabIndex = 4;
            this.botaoVerSenha.UseVisualStyleBackColor = true;
            this.botaoVerSenha.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // lbl_EmailInválido
            // 
            this.lbl_EmailInválido.AccessibleDescription = "Texto";
            this.lbl_EmailInválido.AccessibleName = "Email inválido";
            this.lbl_EmailInválido.AutoSize = true;
            this.lbl_EmailInválido.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_EmailInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_EmailInválido.Location = new System.Drawing.Point(90, 249);
            this.lbl_EmailInválido.Name = "lbl_EmailInválido";
            this.lbl_EmailInválido.Size = new System.Drawing.Size(102, 16);
            this.lbl_EmailInválido.TabIndex = 30;
            this.lbl_EmailInválido.Text = "* Email inválido!";
            this.lbl_EmailInválido.Visible = false;
            // 
            // lbl_SenhaInválida
            // 
            this.lbl_SenhaInválida.AccessibleDescription = "Texto";
            this.lbl_SenhaInválida.AccessibleName = "Senha Inválida";
            this.lbl_SenhaInválida.AutoSize = true;
            this.lbl_SenhaInválida.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_SenhaInválida.ForeColor = System.Drawing.Color.Red;
            this.lbl_SenhaInválida.Location = new System.Drawing.Point(90, 306);
            this.lbl_SenhaInválida.Name = "lbl_SenhaInválida";
            this.lbl_SenhaInválida.Size = new System.Drawing.Size(107, 16);
            this.lbl_SenhaInválida.TabIndex = 31;
            this.lbl_SenhaInválida.Text = "* Senha inválida!";
            this.lbl_SenhaInválida.Visible = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.AccessibleDescription = "Imagem decorativa";
            this.pictureBox3.AccessibleName = "Lasgna";
            this.pictureBox3.Image = global::C__Challenge.Properties.Resources.lasana;
            this.pictureBox3.Location = new System.Drawing.Point(413, 145);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(386, 199);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 36;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.AccessibleDescription = "Imagem decorativa";
            this.pictureBox1.AccessibleName = "Panna cotta";
            this.pictureBox1.Image = global::C__Challenge.Properties.Resources.Panna;
            this.pictureBox1.Location = new System.Drawing.Point(604, 339);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(195, 144);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 35;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.AccessibleDescription = "Imagem decorativa";
            this.pictureBox4.AccessibleName = "Mocha";
            this.pictureBox4.Image = global::C__Challenge.Properties.Resources.Mocha;
            this.pictureBox4.Location = new System.Drawing.Point(413, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(201, 144);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 34;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = global::C__Challenge.Properties.Resources.olho_removebg_preview;
            this.pictureBox10.Location = new System.Drawing.Point(231, 281);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(42, 22);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox10.TabIndex = 27;
            this.pictureBox10.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.AccessibleDescription = "Imagem";
            this.pictureBox2.AccessibleName = "Logo da buon appetito";
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(114, 27);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(223, 201);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.AccessibleDescription = "Imagem decorativa";
            this.pictureBox5.AccessibleName = "Orecchiette";
            this.pictureBox5.Image = global::C__Challenge.Properties.Resources.Orochi;
            this.pictureBox5.Location = new System.Drawing.Point(413, 339);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(195, 144);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 37;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.AccessibleDescription = "Imagem decorativa";
            this.pictureBox6.AccessibleName = "Ravioli";
            this.pictureBox6.Image = global::C__Challenge.Properties.Resources.Ravioli;
            this.pictureBox6.Location = new System.Drawing.Point(604, 3);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(195, 144);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 38;
            this.pictureBox6.TabStop = false;
            // 
            // Login
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Login";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(801, 484);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.lbl_SenhaInválida);
            this.Controls.Add(this.lbl_EmailInválido);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.botaoVerSenha);
            this.Controls.Add(this.labelCadastro);
            this.Controls.Add(this.labelEsqueceuSenha);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.lbl_Senha);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lbl_Email);
            this.Controls.Add(this.Bt_Confirmar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox6);
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Bt_Confirmar;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lbl_Senha;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Label labelEsqueceuSenha;
        private System.Windows.Forms.Label labelCadastro;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.CheckBox botaoVerSenha;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.Label lbl_EmailInválido;
        private System.Windows.Forms.Label lbl_SenhaInválida;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
    }
}

