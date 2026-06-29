namespace C__Challenge
{
    partial class EndereçoMenu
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
            this.bt_Sair = new System.Windows.Forms.Button();
            this.pn_NovoEndereço = new System.Windows.Forms.Panel();
            this.lbl_mais = new System.Windows.Forms.Label();
            this.lbl_NovoEndereço = new System.Windows.Forms.Label();
            this.pb_NovoEndereço = new System.Windows.Forms.PictureBox();
            this.pn_Endereço = new System.Windows.Forms.Panel();
            this.lbl_EndereçoSalvo = new System.Windows.Forms.Label();
            this.pb_EndereçoSalvo = new System.Windows.Forms.PictureBox();
            this.lbl_Endereço = new System.Windows.Forms.Label();
            this.pn_NovoEndereço.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_NovoEndereço)).BeginInit();
            this.pn_Endereço.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_EndereçoSalvo)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_Sair
            // 
            this.bt_Sair.AccessibleDescription = "Botão que fecha o site";
            this.bt_Sair.AccessibleName = "Botão de sair";
            this.bt_Sair.Location = new System.Drawing.Point(3, 3);
            this.bt_Sair.Name = "bt_Sair";
            this.bt_Sair.Size = new System.Drawing.Size(45, 24);
            this.bt_Sair.TabIndex = 51;
            this.bt_Sair.Text = "<";
            this.bt_Sair.UseVisualStyleBackColor = true;
            this.bt_Sair.Click += new System.EventHandler(this.bt_Sair_Click);
            // 
            // pn_NovoEndereço
            // 
            this.pn_NovoEndereço.AccessibleDescription = "Botão";
            this.pn_NovoEndereço.AccessibleName = "Cadastrar novo endereço";
            this.pn_NovoEndereço.BackColor = System.Drawing.Color.White;
            this.pn_NovoEndereço.Controls.Add(this.lbl_mais);
            this.pn_NovoEndereço.Controls.Add(this.lbl_NovoEndereço);
            this.pn_NovoEndereço.Controls.Add(this.pb_NovoEndereço);
            this.pn_NovoEndereço.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pn_NovoEndereço.Location = new System.Drawing.Point(416, 119);
            this.pn_NovoEndereço.Name = "pn_NovoEndereço";
            this.pn_NovoEndereço.Size = new System.Drawing.Size(200, 189);
            this.pn_NovoEndereço.TabIndex = 50;
            this.pn_NovoEndereço.Click += new System.EventHandler(this.pn_NovoEndereço_Click);
            this.pn_NovoEndereço.Paint += new System.Windows.Forms.PaintEventHandler(this.pn_NovoEndereço_Paint);
            this.pn_NovoEndereço.MouseEnter += new System.EventHandler(this.pn_NovoEndereço_MouseEnter);
            this.pn_NovoEndereço.MouseLeave += new System.EventHandler(this.pn_NovoEndereço_MouseLeave);
            // 
            // lbl_mais
            // 
            this.lbl_mais.AccessibleDescription = "texto";
            this.lbl_mais.AccessibleName = "+";
            this.lbl_mais.AutoSize = true;
            this.lbl_mais.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mais.Location = new System.Drawing.Point(153, 0);
            this.lbl_mais.Name = "lbl_mais";
            this.lbl_mais.Size = new System.Drawing.Size(25, 25);
            this.lbl_mais.TabIndex = 2;
            this.lbl_mais.Text = "+";
            this.lbl_mais.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_mais.Click += new System.EventHandler(this.lbl_mais_Click);
            this.lbl_mais.MouseEnter += new System.EventHandler(this.lbl_mais_MouseEnter);
            this.lbl_mais.MouseLeave += new System.EventHandler(this.lbl_mais_MouseLeave);
            // 
            // lbl_NovoEndereço
            // 
            this.lbl_NovoEndereço.AccessibleDescription = "Texto";
            this.lbl_NovoEndereço.AccessibleName = "Cadastrar  novo endereço";
            this.lbl_NovoEndereço.BackColor = System.Drawing.Color.Transparent;
            this.lbl_NovoEndereço.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NovoEndereço.Location = new System.Drawing.Point(3, 102);
            this.lbl_NovoEndereço.Name = "lbl_NovoEndereço";
            this.lbl_NovoEndereço.Size = new System.Drawing.Size(194, 92);
            this.lbl_NovoEndereço.TabIndex = 0;
            this.lbl_NovoEndereço.Text = "Cadastrar novo endereço";
            this.lbl_NovoEndereço.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_NovoEndereço.Click += new System.EventHandler(this.lbl_NovoEndereço_Click);
            this.lbl_NovoEndereço.MouseEnter += new System.EventHandler(this.lbl_NovoEndereço_MouseEnter);
            this.lbl_NovoEndereço.MouseLeave += new System.EventHandler(this.lbl_NovoEndereço_MouseLeave);
            // 
            // pb_NovoEndereço
            // 
            this.pb_NovoEndereço.AccessibleDescription = "Imagem";
            this.pb_NovoEndereço.AccessibleName = "Casa";
            this.pb_NovoEndereço.BackColor = System.Drawing.Color.Transparent;
            this.pb_NovoEndereço.Image = global::C__Challenge.Properties.Resources.casa_removebg_preview;
            this.pb_NovoEndereço.Location = new System.Drawing.Point(41, 0);
            this.pb_NovoEndereço.Name = "pb_NovoEndereço";
            this.pb_NovoEndereço.Size = new System.Drawing.Size(122, 109);
            this.pb_NovoEndereço.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_NovoEndereço.TabIndex = 2;
            this.pb_NovoEndereço.TabStop = false;
            this.pb_NovoEndereço.Click += new System.EventHandler(this.pb_NovoEndereço_Click);
            this.pb_NovoEndereço.MouseEnter += new System.EventHandler(this.pb_NovoEndereço_MouseEnter);
            this.pb_NovoEndereço.MouseLeave += new System.EventHandler(this.pb_NovoEndereço_MouseLeave);
            // 
            // pn_Endereço
            // 
            this.pn_Endereço.AccessibleDescription = "Botão";
            this.pn_Endereço.AccessibleName = "Utilizar Endereço salvo";
            this.pn_Endereço.BackColor = System.Drawing.Color.White;
            this.pn_Endereço.Controls.Add(this.lbl_EndereçoSalvo);
            this.pn_Endereço.Controls.Add(this.pb_EndereçoSalvo);
            this.pn_Endereço.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pn_Endereço.Location = new System.Drawing.Point(200, 119);
            this.pn_Endereço.Name = "pn_Endereço";
            this.pn_Endereço.Size = new System.Drawing.Size(200, 189);
            this.pn_Endereço.TabIndex = 49;
            this.pn_Endereço.Click += new System.EventHandler(this.pn_Endereço_Click);
            this.pn_Endereço.Paint += new System.Windows.Forms.PaintEventHandler(this.pn_Endereço_Paint);
            this.pn_Endereço.MouseEnter += new System.EventHandler(this.pn_Endereço_MouseEnter);
            this.pn_Endereço.MouseLeave += new System.EventHandler(this.pn_Endereço_MouseLeave);
            // 
            // lbl_EndereçoSalvo
            // 
            this.lbl_EndereçoSalvo.AccessibleDescription = "Texto";
            this.lbl_EndereçoSalvo.AccessibleName = "Utilizar método de pagamento salvo";
            this.lbl_EndereçoSalvo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_EndereçoSalvo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EndereçoSalvo.Location = new System.Drawing.Point(3, 97);
            this.lbl_EndereçoSalvo.Name = "lbl_EndereçoSalvo";
            this.lbl_EndereçoSalvo.Size = new System.Drawing.Size(194, 74);
            this.lbl_EndereçoSalvo.TabIndex = 0;
            this.lbl_EndereçoSalvo.Text = "Utilizar endereço salvo";
            this.lbl_EndereçoSalvo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_EndereçoSalvo.Click += new System.EventHandler(this.lbl_EndereçoSalvo_Click);
            this.lbl_EndereçoSalvo.MouseEnter += new System.EventHandler(this.lbl_EndereçoSalvo_MouseEnter);
            this.lbl_EndereçoSalvo.MouseLeave += new System.EventHandler(this.lbl_EndereçoSalvo_MouseLeave);
            // 
            // pb_EndereçoSalvo
            // 
            this.pb_EndereçoSalvo.AccessibleDescription = "Imagem";
            this.pb_EndereçoSalvo.AccessibleName = "Casa";
            this.pb_EndereçoSalvo.BackColor = System.Drawing.Color.Transparent;
            this.pb_EndereçoSalvo.Image = global::C__Challenge.Properties.Resources.casa_removebg_preview;
            this.pb_EndereçoSalvo.Location = new System.Drawing.Point(35, 0);
            this.pb_EndereçoSalvo.Name = "pb_EndereçoSalvo";
            this.pb_EndereçoSalvo.Size = new System.Drawing.Size(122, 109);
            this.pb_EndereçoSalvo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_EndereçoSalvo.TabIndex = 1;
            this.pb_EndereçoSalvo.TabStop = false;
            this.pb_EndereçoSalvo.Click += new System.EventHandler(this.pb_EndereçoSalvo_Click);
            this.pb_EndereçoSalvo.MouseEnter += new System.EventHandler(this.pb_EndereçoSalvo_MouseEnter);
            this.pb_EndereçoSalvo.MouseLeave += new System.EventHandler(this.pb_EndereçoSalvo_MouseLeave);
            // 
            // lbl_Endereço
            // 
            this.lbl_Endereço.AccessibleDescription = "Título";
            this.lbl_Endereço.AccessibleName = "Endereço";
            this.lbl_Endereço.AutoSize = true;
            this.lbl_Endereço.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Endereço.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Endereço.Location = new System.Drawing.Point(301, 21);
            this.lbl_Endereço.Name = "lbl_Endereço";
            this.lbl_Endereço.Size = new System.Drawing.Size(192, 46);
            this.lbl_Endereço.TabIndex = 48;
            this.lbl_Endereço.Text = "Endereço";
            // 
            // EndereçoMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bt_Sair);
            this.Controls.Add(this.pn_NovoEndereço);
            this.Controls.Add(this.pn_Endereço);
            this.Controls.Add(this.lbl_Endereço);
            this.MaximizeBox = false;
            this.Name = "EndereçoMenu";
            this.Text = "EndereçoMenu";
            this.Load += new System.EventHandler(this.EndereçoMenu_Load);
            this.pn_NovoEndereço.ResumeLayout(false);
            this.pn_NovoEndereço.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_NovoEndereço)).EndInit();
            this.pn_Endereço.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_EndereçoSalvo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bt_Sair;
        private System.Windows.Forms.Panel pn_NovoEndereço;
        private System.Windows.Forms.Label lbl_mais;
        private System.Windows.Forms.Label lbl_NovoEndereço;
        private System.Windows.Forms.PictureBox pb_NovoEndereço;
        private System.Windows.Forms.Panel pn_Endereço;
        private System.Windows.Forms.Label lbl_EndereçoSalvo;
        private System.Windows.Forms.PictureBox pb_EndereçoSalvo;
        private System.Windows.Forms.Label lbl_Endereço;
    }
}