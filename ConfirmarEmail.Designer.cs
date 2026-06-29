namespace C__Challenge
{
    partial class ConfirmarEmail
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbl_ConfirmarEmail = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.bt_Voltar = new System.Windows.Forms.Button();
            this.lbl_EmailInválido = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AccessibleDescription = "Texto";
            this.label1.AccessibleName = "Email";
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label1.Location = new System.Drawing.Point(208, 202);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.AccessibleDescription = "Caixa de texto";
            this.txtEmail.AccessibleName = "Email";
            this.txtEmail.Location = new System.Drawing.Point(268, 202);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(278, 22);
            this.txtEmail.TabIndex = 11;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.txtEmail_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.txtEmail_Leave);
            // 
            // lbl_ConfirmarEmail
            // 
            this.lbl_ConfirmarEmail.AccessibleDescription = "Título";
            this.lbl_ConfirmarEmail.AccessibleName = "Confirmar Email";
            this.lbl_ConfirmarEmail.AutoSize = true;
            this.lbl_ConfirmarEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_ConfirmarEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ConfirmarEmail.Location = new System.Drawing.Point(260, 35);
            this.lbl_ConfirmarEmail.Name = "lbl_ConfirmarEmail";
            this.lbl_ConfirmarEmail.Size = new System.Drawing.Size(301, 46);
            this.lbl_ConfirmarEmail.TabIndex = 19;
            this.lbl_ConfirmarEmail.Text = "Confirmar email";
            // 
            // pictureBox1
            // 
            this.pictureBox1.AccessibleDescription = "Imagem";
            this.pictureBox1.AccessibleName = "Logo da buon appetito";
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::C__Challenge.Properties.Resources.Brown_Retro_Vintage_Cafe_and_Restaurant_Label_Logo_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(144, 135);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão ";
            this.bt_Confirmar.AccessibleName = "Confirmar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.GhostWhite;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Enabled = false;
            this.bt_Confirmar.Location = new System.Drawing.Point(442, 355);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 21;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.bt_Confirmar_Click);
            // 
            // bt_Voltar
            // 
            this.bt_Voltar.AccessibleDescription = "Botão ";
            this.bt_Voltar.AccessibleName = "Voltar";
            this.bt_Voltar.BackColor = System.Drawing.Color.GhostWhite;
            this.bt_Voltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Voltar.Location = new System.Drawing.Point(187, 355);
            this.bt_Voltar.Name = "bt_Voltar";
            this.bt_Voltar.Size = new System.Drawing.Size(219, 45);
            this.bt_Voltar.TabIndex = 25;
            this.bt_Voltar.Text = "Voltar";
            this.bt_Voltar.UseVisualStyleBackColor = false;
            this.bt_Voltar.Click += new System.EventHandler(this.bt_Voltar_Click);
            // 
            // lbl_EmailInválido
            // 
            this.lbl_EmailInválido.AccessibleDescription = "Texto";
            this.lbl_EmailInválido.AccessibleName = "Email não cadastrado";
            this.lbl_EmailInválido.AutoSize = true;
            this.lbl_EmailInválido.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_EmailInválido.ForeColor = System.Drawing.Color.Red;
            this.lbl_EmailInválido.Location = new System.Drawing.Point(570, 208);
            this.lbl_EmailInválido.Name = "lbl_EmailInválido";
            this.lbl_EmailInválido.Size = new System.Drawing.Size(99, 16);
            this.lbl_EmailInválido.TabIndex = 27;
            this.lbl_EmailInválido.Text = "* Email inválido";
            this.lbl_EmailInválido.Visible = false;
            // 
            // ConfirmarEmail
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Confirmação de email";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_EmailInválido);
            this.Controls.Add(this.bt_Voltar);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbl_ConfirmarEmail);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEmail);
            this.Name = "ConfirmarEmail";
            this.Text = "ConfirmarEmail";
            this.Load += new System.EventHandler(this.ConfirmarEmail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lbl_ConfirmarEmail;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.Button bt_Voltar;
        private System.Windows.Forms.Label lbl_EmailInválido;
    }
}