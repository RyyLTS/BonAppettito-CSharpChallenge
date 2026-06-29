namespace C__Challenge
{
    partial class Pagamento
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
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.txtNumCartao = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_CVV = new System.Windows.Forms.Label();
            this.txtCVV = new System.Windows.Forms.TextBox();
            this.botaoVoltar = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lbl_NumCartãoInválido = new System.Windows.Forms.Label();
            this.lbl_CVVInválido = new System.Windows.Forms.Label();
            this.lbl_VencimentoInválido = new System.Windows.Forms.Label();
            this.lbl_NomeDoTitularInválido = new System.Windows.Forms.Label();
            this.txtVencimento = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNome
            // 
            this.txtNome.AccessibleDescription = "Caixa de texto";
            this.txtNome.AccessibleName = "Nome do titular";
            this.txtNome.Location = new System.Drawing.Point(304, 151);
            this.txtNome.MaxLength = 50;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(293, 22);
            this.txtNome.TabIndex = 9;
            this.txtNome.TextChanged += new System.EventHandler(this.txtNome_TextChanged);
            this.txtNome.Enter += new System.EventHandler(this.textBox1_Enter);
            this.txtNome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNome_KeyPress);
            this.txtNome.Leave += new System.EventHandler(this.textBox1_Leave);
            // 
            // label1
            // 
            this.label1.AccessibleDescription = "Texto";
            this.label1.AccessibleName = "Nome do titular";
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label1.Location = new System.Drawing.Point(163, 157);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Nome do titular:";
            // 
            // label5
            // 
            this.label5.AccessibleDescription = "Título";
            this.label5.AccessibleName = "Método de pagamento";
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(200, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(419, 46);
            this.label5.TabIndex = 17;
            this.label5.Text = "Método de pagamento";
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão";
            this.bt_Confirmar.AccessibleName = "Continuar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.GhostWhite;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Enabled = false;
            this.bt_Confirmar.Location = new System.Drawing.Point(378, 357);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 13;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtNumCartao
            // 
            this.txtNumCartao.AccessibleDescription = "Caixa de texto";
            this.txtNumCartao.AccessibleName = "Número do cartão";
            this.txtNumCartao.Location = new System.Drawing.Point(304, 191);
            this.txtNumCartao.MaxLength = 16;
            this.txtNumCartao.Name = "txtNumCartao";
            this.txtNumCartao.Size = new System.Drawing.Size(293, 22);
            this.txtNumCartao.TabIndex = 10;
            this.txtNumCartao.TextChanged += new System.EventHandler(this.txtNumCartao_TextChanged);
            this.txtNumCartao.Enter += new System.EventHandler(this.textBox2_Enter);
            this.txtNumCartao.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumCartao_KeyPress);
            this.txtNumCartao.Leave += new System.EventHandler(this.textBox2_Leave);
            // 
            // label2
            // 
            this.label2.AccessibleDescription = "Texto";
            this.label2.AccessibleName = "Número do cartão";
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label2.Location = new System.Drawing.Point(163, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 16);
            this.label2.TabIndex = 22;
            this.label2.Text = "Número de cartão:";
            // 
            // label4
            // 
            this.label4.AccessibleDescription = "Texto";
            this.label4.AccessibleName = "Validade";
            this.label4.AutoSize = true;
            this.label4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label4.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.label4.Location = new System.Drawing.Point(163, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 16);
            this.label4.TabIndex = 24;
            this.label4.Text = "Vencimento:";
            // 
            // lbl_CVV
            // 
            this.lbl_CVV.AccessibleDescription = "Texto";
            this.lbl_CVV.AccessibleName = "Valor de validação de cartão (CVV)";
            this.lbl_CVV.AutoSize = true;
            this.lbl_CVV.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_CVV.Location = new System.Drawing.Point(163, 266);
            this.lbl_CVV.Name = "lbl_CVV";
            this.lbl_CVV.Size = new System.Drawing.Size(37, 16);
            this.lbl_CVV.TabIndex = 25;
            this.lbl_CVV.Text = "CVV:";
            // 
            // txtCVV
            // 
            this.txtCVV.AccessibleDescription = "Caixa de texto";
            this.txtCVV.AccessibleName = "Código de validação";
            this.txtCVV.Location = new System.Drawing.Point(304, 266);
            this.txtCVV.MaxLength = 3;
            this.txtCVV.Name = "txtCVV";
            this.txtCVV.Size = new System.Drawing.Size(54, 22);
            this.txtCVV.TabIndex = 12;
            this.txtCVV.TextChanged += new System.EventHandler(this.txtCVV_TextChanged);
            this.txtCVV.Enter += new System.EventHandler(this.txtCVV_Enter);
            this.txtCVV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCVV_KeyPress);
            this.txtCVV.Leave += new System.EventHandler(this.txtCVV_Leave);
            // 
            // botaoVoltar
            // 
            this.botaoVoltar.AccessibleDescription = "Botão";
            this.botaoVoltar.AccessibleName = "Voltar";
            this.botaoVoltar.BackColor = System.Drawing.Color.White;
            this.botaoVoltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botaoVoltar.Location = new System.Drawing.Point(149, 357);
            this.botaoVoltar.Name = "botaoVoltar";
            this.botaoVoltar.Size = new System.Drawing.Size(219, 45);
            this.botaoVoltar.TabIndex = 14;
            this.botaoVoltar.Text = "Voltar";
            this.botaoVoltar.UseVisualStyleBackColor = false;
            this.botaoVoltar.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.AccessibleDescription = "Imagem";
            this.pictureBox2.AccessibleName = "Logo da buon appetito";
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::C__Challenge.Properties.Resources.Brown_Retro_Vintage_Cafe_and_Restaurant_Label_Logo_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(-5, -4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(144, 135);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 27;
            this.pictureBox2.TabStop = false;
            // 
            // lbl_NumCartãoInválido
            // 
            this.lbl_NumCartãoInválido.AccessibleDescription = "Texto";
            this.lbl_NumCartãoInválido.AccessibleName = "Número do cartão inválido";
            this.lbl_NumCartãoInválido.AutoSize = true;
            this.lbl_NumCartãoInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.lbl_NumCartãoInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_NumCartãoInválido.Location = new System.Drawing.Point(596, 191);
            this.lbl_NumCartãoInválido.Name = "lbl_NumCartãoInválido";
            this.lbl_NumCartãoInválido.Size = new System.Drawing.Size(113, 16);
            this.lbl_NumCartãoInválido.TabIndex = 30;
            this.lbl_NumCartãoInválido.Text = "* Número inválido";
            this.lbl_NumCartãoInválido.Visible = false;
            // 
            // lbl_CVVInválido
            // 
            this.lbl_CVVInválido.AccessibleDescription = "Texto";
            this.lbl_CVVInválido.AccessibleName = "CVV inválido";
            this.lbl_CVVInválido.AutoSize = true;
            this.lbl_CVVInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.lbl_CVVInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_CVVInválido.Location = new System.Drawing.Point(364, 266);
            this.lbl_CVVInválido.Name = "lbl_CVVInválido";
            this.lbl_CVVInválido.Size = new System.Drawing.Size(92, 16);
            this.lbl_CVVInválido.TabIndex = 31;
            this.lbl_CVVInválido.Text = "* CVV inválido";
            this.lbl_CVVInválido.Visible = false;
            // 
            // lbl_VencimentoInválido
            // 
            this.lbl_VencimentoInválido.AccessibleDescription = "Texto";
            this.lbl_VencimentoInválido.AccessibleName = "Data de vencimento inválida";
            this.lbl_VencimentoInválido.AutoSize = true;
            this.lbl_VencimentoInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.lbl_VencimentoInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_VencimentoInválido.Location = new System.Drawing.Point(364, 230);
            this.lbl_VencimentoInválido.Name = "lbl_VencimentoInválido";
            this.lbl_VencimentoInválido.Size = new System.Drawing.Size(94, 16);
            this.lbl_VencimentoInválido.TabIndex = 32;
            this.lbl_VencimentoInválido.Text = "* Data inválida";
            this.lbl_VencimentoInválido.Visible = false;
            // 
            // lbl_NomeDoTitularInválido
            // 
            this.lbl_NomeDoTitularInválido.AccessibleDescription = "Texto";
            this.lbl_NomeDoTitularInválido.AccessibleName = "Nome inválido";
            this.lbl_NomeDoTitularInválido.AutoSize = true;
            this.lbl_NomeDoTitularInválido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.lbl_NomeDoTitularInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_NomeDoTitularInválido.Location = new System.Drawing.Point(598, 151);
            this.lbl_NomeDoTitularInválido.Name = "lbl_NomeDoTitularInválido";
            this.lbl_NomeDoTitularInválido.Size = new System.Drawing.Size(102, 16);
            this.lbl_NomeDoTitularInválido.TabIndex = 34;
            this.lbl_NomeDoTitularInválido.Text = "* Nome inválido";
            this.lbl_NomeDoTitularInválido.Visible = false;
            // 
            // txtVencimento
            // 
            this.txtVencimento.AccessibleDescription = "Caixa de texto";
            this.txtVencimento.AccessibleName = "Vencimento";
            this.txtVencimento.Location = new System.Drawing.Point(304, 227);
            this.txtVencimento.Mask = "00/00";
            this.txtVencimento.Name = "txtVencimento";
            this.txtVencimento.Size = new System.Drawing.Size(54, 22);
            this.txtVencimento.TabIndex = 11;
            // 
            // Pagamento
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Método de pagamento";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtVencimento);
            this.Controls.Add(this.lbl_NomeDoTitularInválido);
            this.Controls.Add(this.lbl_VencimentoInválido);
            this.Controls.Add(this.lbl_CVVInválido);
            this.Controls.Add(this.lbl_NumCartãoInválido);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.botaoVoltar);
            this.Controls.Add(this.txtCVV);
            this.Controls.Add(this.lbl_CVV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNumCartao);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNome);
            this.MaximizeBox = false;
            this.Name = "Pagamento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastrar método de pagamento";
            this.Load += new System.EventHandler(this.Pagamento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.TextBox txtNumCartao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_CVV;
        private System.Windows.Forms.TextBox txtCVV;
        private System.Windows.Forms.Button botaoVoltar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbl_NumCartãoInválido;
        private System.Windows.Forms.Label lbl_CVVInválido;
        private System.Windows.Forms.Label lbl_VencimentoInválido;
        private System.Windows.Forms.Label lbl_NomeDoTitularInválido;
        private System.Windows.Forms.MaskedTextBox txtVencimento;
    }
}