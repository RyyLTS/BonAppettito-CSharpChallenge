namespace C__Challenge
{
    partial class Cadastro2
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
            this.Email = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ConfirmarSenha = new System.Windows.Forms.Label();
            this.Senha = new System.Windows.Forms.Label();
            this.txtConfirmarSenha = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.InformaçõesPessoais = new System.Windows.Forms.Label();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.botaoCancelar = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.lbl_ConfirmaçãoInválida = new System.Windows.Forms.Label();
            this.lbl_EmailInválido = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_MostrarForcaSenha = new System.Windows.Forms.Label();
            this.txt_CPF = new System.Windows.Forms.MaskedTextBox();
            this.lbl_CPF = new System.Windows.Forms.Label();
            this.lbl_CpfInválido = new System.Windows.Forms.Label();
            this.txt_Nome = new System.Windows.Forms.TextBox();
            this.lbl_NomeCompleto = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_NomeInvalido = new System.Windows.Forms.Label();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Email
            // 
            this.Email.AccessibleDescription = "Texto";
            this.Email.AccessibleName = "Email:";
            this.Email.AutoSize = true;
            this.Email.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Email.Location = new System.Drawing.Point(186, 201);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(44, 16);
            this.Email.TabIndex = 1;
            this.Email.Text = "Email:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 295);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(244, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(244, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 4;
            // 
            // ConfirmarSenha
            // 
            this.ConfirmarSenha.AccessibleDescription = "Texto";
            this.ConfirmarSenha.AccessibleName = "Confirmar senha:";
            this.ConfirmarSenha.AutoSize = true;
            this.ConfirmarSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ConfirmarSenha.Location = new System.Drawing.Point(186, 279);
            this.ConfirmarSenha.Name = "ConfirmarSenha";
            this.ConfirmarSenha.Size = new System.Drawing.Size(107, 16);
            this.ConfirmarSenha.TabIndex = 6;
            this.ConfirmarSenha.Text = "Confirmar senha:";
            // 
            // Senha
            // 
            this.Senha.AccessibleDescription = "Texto";
            this.Senha.AccessibleName = "Senha:";
            this.Senha.AutoSize = true;
            this.Senha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Senha.Location = new System.Drawing.Point(186, 242);
            this.Senha.Name = "Senha";
            this.Senha.Size = new System.Drawing.Size(49, 16);
            this.Senha.TabIndex = 7;
            this.Senha.Text = "Senha:";
            // 
            // txtConfirmarSenha
            // 
            this.txtConfirmarSenha.AccessibleDescription = "Caixa de texto";
            this.txtConfirmarSenha.AccessibleName = "Confirmar senha";
            this.txtConfirmarSenha.Location = new System.Drawing.Point(299, 276);
            this.txtConfirmarSenha.MaxLength = 12;
            this.txtConfirmarSenha.Name = "txtConfirmarSenha";
            this.txtConfirmarSenha.Size = new System.Drawing.Size(136, 22);
            this.txtConfirmarSenha.TabIndex = 50;
            this.txtConfirmarSenha.UseSystemPasswordChar = true;
            this.txtConfirmarSenha.TextChanged += new System.EventHandler(this.txtConfirmarSenha_TextChanged);
            this.txtConfirmarSenha.Enter += new System.EventHandler(this.txtConfirmarSenha_Enter);
            this.txtConfirmarSenha.Leave += new System.EventHandler(this.txtConfirmarSenha_Leave);
            // 
            // txtSenha
            // 
            this.txtSenha.AccessibleDescription = "Caixa de texto";
            this.txtSenha.AccessibleName = "Senha";
            this.txtSenha.Location = new System.Drawing.Point(299, 239);
            this.txtSenha.MaxLength = 12;
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Size = new System.Drawing.Size(136, 22);
            this.txtSenha.TabIndex = 49;
            this.txtSenha.UseSystemPasswordChar = true;
            this.txtSenha.TextChanged += new System.EventHandler(this.txtSenha_TextChanged);
            this.txtSenha.Enter += new System.EventHandler(this.txtSenha_Enter);
            this.txtSenha.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSenha_KeyDown);
            this.txtSenha.Leave += new System.EventHandler(this.txtSenha_Leave);
            // 
            // txtEmail
            // 
            this.txtEmail.AccessibleDescription = "Caixa de texto";
            this.txtEmail.AccessibleName = "Email";
            this.txtEmail.Location = new System.Drawing.Point(299, 201);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(335, 22);
            this.txtEmail.TabIndex = 48;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.txtEmail_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.txtEmail_Leave);
            // 
            // InformaçõesPessoais
            // 
            this.InformaçõesPessoais.AccessibleDescription = "Título";
            this.InformaçõesPessoais.AccessibleName = "Informações pessoais";
            this.InformaçõesPessoais.AutoSize = true;
            this.InformaçõesPessoais.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.InformaçõesPessoais.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InformaçõesPessoais.Location = new System.Drawing.Point(181, 22);
            this.InformaçõesPessoais.Name = "InformaçõesPessoais";
            this.InformaçõesPessoais.Size = new System.Drawing.Size(429, 46);
            this.InformaçõesPessoais.TabIndex = 11;
            this.InformaçõesPessoais.Text = "Informações pessoais";
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão ";
            this.bt_Confirmar.AccessibleName = "Confirmar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.White;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Location = new System.Drawing.Point(415, 362);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 51;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.button2_Click);
            // 
            // botaoCancelar
            // 
            this.botaoCancelar.AccessibleDescription = "Botão ";
            this.botaoCancelar.AccessibleName = "Cancelar";
            this.botaoCancelar.BackColor = System.Drawing.Color.White;
            this.botaoCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botaoCancelar.Location = new System.Drawing.Point(180, 362);
            this.botaoCancelar.Name = "botaoCancelar";
            this.botaoCancelar.Size = new System.Drawing.Size(219, 45);
            this.botaoCancelar.TabIndex = 52;
            this.botaoCancelar.Text = "Cancelar";
            this.botaoCancelar.UseVisualStyleBackColor = false;
            this.botaoCancelar.Click += new System.EventHandler(this.button1_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AccessibleDescription = "Botão de seleção";
            this.checkBox1.AccessibleName = "Ver senha";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(442, 242);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(18, 17);
            this.checkBox1.TabIndex = 24;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // lbl_ConfirmaçãoInválida
            // 
            this.lbl_ConfirmaçãoInválida.AccessibleDescription = "Asterísco (Confirmação de senha inválida)";
            this.lbl_ConfirmaçãoInválida.AccessibleName = "Asterísco";
            this.lbl_ConfirmaçãoInválida.AutoSize = true;
            this.lbl_ConfirmaçãoInválida.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ConfirmaçãoInválida.ForeColor = System.Drawing.Color.Red;
            this.lbl_ConfirmaçãoInválida.Location = new System.Drawing.Point(441, 276);
            this.lbl_ConfirmaçãoInválida.Name = "lbl_ConfirmaçãoInválida";
            this.lbl_ConfirmaçãoInválida.Size = new System.Drawing.Size(169, 16);
            this.lbl_ConfirmaçãoInválida.TabIndex = 36;
            this.lbl_ConfirmaçãoInválida.Text = "* As senhas não coincídem";
            this.lbl_ConfirmaçãoInválida.Visible = false;
            // 
            // lbl_EmailInválido
            // 
            this.lbl_EmailInválido.AccessibleDescription = "Asterísco (Email inválido)";
            this.lbl_EmailInválido.AccessibleName = "Asterísco";
            this.lbl_EmailInválido.AutoSize = true;
            this.lbl_EmailInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EmailInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_EmailInválido.Location = new System.Drawing.Point(640, 201);
            this.lbl_EmailInválido.Name = "lbl_EmailInválido";
            this.lbl_EmailInválido.Size = new System.Drawing.Size(99, 16);
            this.lbl_EmailInválido.TabIndex = 38;
            this.lbl_EmailInválido.Text = "* Email inválido";
            this.lbl_EmailInválido.Visible = false;
            // 
            // label5
            // 
            this.label5.AccessibleDescription = "Texto";
            this.label5.AccessibleName = "Email:";
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label5.Location = new System.Drawing.Point(539, 237);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 39;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // lbl_MostrarForcaSenha
            // 
            this.lbl_MostrarForcaSenha.AccessibleDescription = "Texto";
            this.lbl_MostrarForcaSenha.AccessibleName = "Email:";
            this.lbl_MostrarForcaSenha.AutoSize = true;
            this.lbl_MostrarForcaSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_MostrarForcaSenha.Location = new System.Drawing.Point(545, 237);
            this.lbl_MostrarForcaSenha.Name = "lbl_MostrarForcaSenha";
            this.lbl_MostrarForcaSenha.Size = new System.Drawing.Size(0, 16);
            this.lbl_MostrarForcaSenha.TabIndex = 40;
            // 
            // txt_CPF
            // 
            this.txt_CPF.AccessibleDescription = "Caixa de texto CPF";
            this.txt_CPF.AccessibleName = "CPF";
            this.txt_CPF.Location = new System.Drawing.Point(299, 157);
            this.txt_CPF.Mask = "000,000,000-00";
            this.txt_CPF.Name = "txt_CPF";
            this.txt_CPF.Size = new System.Drawing.Size(100, 22);
            this.txt_CPF.TabIndex = 47;
            this.txt_CPF.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txt_CPF_MaskInputRejected);
            this.txt_CPF.TextChanged += new System.EventHandler(this.txt_CPF_TextChanged);
            this.txt_CPF.Enter += new System.EventHandler(this.txt_CPF_Enter);
            this.txt_CPF.Leave += new System.EventHandler(this.txt_CPF_Leave);
            // 
            // lbl_CPF
            // 
            this.lbl_CPF.AccessibleDescription = "Texto";
            this.lbl_CPF.AccessibleName = "CPf";
            this.lbl_CPF.AutoSize = true;
            this.lbl_CPF.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_CPF.Location = new System.Drawing.Point(186, 163);
            this.lbl_CPF.Name = "lbl_CPF";
            this.lbl_CPF.Size = new System.Drawing.Size(36, 16);
            this.lbl_CPF.TabIndex = 42;
            this.lbl_CPF.Text = "CPF:";
            // 
            // lbl_CpfInválido
            // 
            this.lbl_CpfInválido.AccessibleDescription = "Texto";
            this.lbl_CpfInválido.AccessibleName = "Cpf inválido";
            this.lbl_CpfInválido.AutoSize = true;
            this.lbl_CpfInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CpfInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_CpfInválido.Location = new System.Drawing.Point(405, 160);
            this.lbl_CpfInválido.Name = "lbl_CpfInválido";
            this.lbl_CpfInválido.Size = new System.Drawing.Size(91, 16);
            this.lbl_CpfInválido.TabIndex = 43;
            this.lbl_CpfInválido.Text = "* CPF inválido";
            this.lbl_CpfInválido.Visible = false;
            // 
            // txt_Nome
            // 
            this.txt_Nome.AccessibleDescription = "Caixa de texto";
            this.txt_Nome.AccessibleName = "Nome Completo";
            this.txt_Nome.Location = new System.Drawing.Point(299, 113);
            this.txt_Nome.MaxLength = 50;
            this.txt_Nome.Name = "txt_Nome";
            this.txt_Nome.Size = new System.Drawing.Size(335, 22);
            this.txt_Nome.TabIndex = 46;
            this.txt_Nome.TextChanged += new System.EventHandler(this.txt_Nome_TextChanged);
            this.txt_Nome.Enter += new System.EventHandler(this.txt_Nome_Enter);
            this.txt_Nome.Leave += new System.EventHandler(this.txt_Nome_Leave);
            // 
            // lbl_NomeCompleto
            // 
            this.lbl_NomeCompleto.AccessibleDescription = "Texto";
            this.lbl_NomeCompleto.AccessibleName = "Nome completo";
            this.lbl_NomeCompleto.AutoSize = true;
            this.lbl_NomeCompleto.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_NomeCompleto.Location = new System.Drawing.Point(186, 116);
            this.lbl_NomeCompleto.Name = "lbl_NomeCompleto";
            this.lbl_NomeCompleto.Size = new System.Drawing.Size(108, 16);
            this.lbl_NomeCompleto.TabIndex = 45;
            this.lbl_NomeCompleto.Text = "Nome Completo:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(244, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 16);
            this.label6.TabIndex = 44;
            // 
            // lbl_NomeInvalido
            // 
            this.lbl_NomeInvalido.AccessibleDescription = "Texto";
            this.lbl_NomeInvalido.AccessibleName = "Nome inválido";
            this.lbl_NomeInvalido.AutoSize = true;
            this.lbl_NomeInvalido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NomeInvalido.ForeColor = System.Drawing.Color.Red;
            this.lbl_NomeInvalido.Location = new System.Drawing.Point(648, 116);
            this.lbl_NomeInvalido.Name = "lbl_NomeInvalido";
            this.lbl_NomeInvalido.Size = new System.Drawing.Size(102, 16);
            this.lbl_NomeInvalido.TabIndex = 47;
            this.lbl_NomeInvalido.Text = "* Nome inválido";
            this.lbl_NomeInvalido.Visible = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = global::C__Challenge.Properties.Resources.olho_removebg_preview;
            this.pictureBox10.Location = new System.Drawing.Point(466, 239);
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
            this.pictureBox1.Location = new System.Drawing.Point(-3, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(144, 135);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // Cadastro2
            // 
            this.AccessibleDescription = "Tela de cadastro";
            this.AccessibleName = "Cadastro";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_NomeInvalido);
            this.Controls.Add(this.txt_Nome);
            this.Controls.Add(this.lbl_NomeCompleto);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbl_CpfInválido);
            this.Controls.Add(this.lbl_CPF);
            this.Controls.Add(this.txt_CPF);
            this.Controls.Add(this.lbl_MostrarForcaSenha);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_EmailInválido);
            this.Controls.Add(this.lbl_ConfirmaçãoInválida);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.botaoCancelar);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.InformaçõesPessoais);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.txtConfirmarSenha);
            this.Controls.Add(this.Senha);
            this.Controls.Add(this.ConfirmarSenha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Email);
            this.MaximizeBox = false;
            this.Name = "Cadastro2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro2";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label ConfirmarSenha;
        private System.Windows.Forms.Label Senha;
        private System.Windows.Forms.TextBox txtConfirmarSenha;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label InformaçõesPessoais;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.Button botaoCancelar;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.Label lbl_ConfirmaçãoInválida;
        private System.Windows.Forms.Label lbl_EmailInválido;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_MostrarForcaSenha;
        private System.Windows.Forms.MaskedTextBox txt_CPF;
        private System.Windows.Forms.Label lbl_CPF;
        private System.Windows.Forms.Label lbl_CpfInválido;
        private System.Windows.Forms.TextBox txt_Nome;
        private System.Windows.Forms.Label lbl_NomeCompleto;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_NomeInvalido;
    }
}