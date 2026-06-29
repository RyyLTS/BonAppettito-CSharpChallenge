namespace C__Challenge
{
    partial class EndereçosSalvos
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
            this.bt_Voltar = new System.Windows.Forms.Button();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.lbl_EndereçosSalvos = new System.Windows.Forms.Label();
            this.lbl_Endereço = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // bt_Voltar
            // 
            this.bt_Voltar.AccessibleDescription = "Botão ";
            this.bt_Voltar.AccessibleName = "Voltar";
            this.bt_Voltar.BackColor = System.Drawing.Color.White;
            this.bt_Voltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Voltar.Location = new System.Drawing.Point(153, 373);
            this.bt_Voltar.Name = "bt_Voltar";
            this.bt_Voltar.Size = new System.Drawing.Size(219, 45);
            this.bt_Voltar.TabIndex = 29;
            this.bt_Voltar.Text = "Voltar";
            this.bt_Voltar.UseVisualStyleBackColor = false;
            this.bt_Voltar.Click += new System.EventHandler(this.bt_Voltar_Click);
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão ";
            this.bt_Confirmar.AccessibleName = "Confirmar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.White;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Enabled = false;
            this.bt_Confirmar.Location = new System.Drawing.Point(416, 373);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 28;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.bt_Confirmar_Click);
            // 
            // lbl_EndereçosSalvos
            // 
            this.lbl_EndereçosSalvos.AccessibleDescription = "Título";
            this.lbl_EndereçosSalvos.AccessibleName = "Endereço salvo";
            this.lbl_EndereçosSalvos.AutoSize = true;
            this.lbl_EndereçosSalvos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_EndereçosSalvos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EndereçosSalvos.Location = new System.Drawing.Point(243, 26);
            this.lbl_EndereçosSalvos.Name = "lbl_EndereçosSalvos";
            this.lbl_EndereçosSalvos.Size = new System.Drawing.Size(296, 46);
            this.lbl_EndereçosSalvos.TabIndex = 27;
            this.lbl_EndereçosSalvos.Text = "Endereço salvo";
            // 
            // lbl_Endereço
            // 
            this.lbl_Endereço.AccessibleDescription = "Endereço";
            this.lbl_Endereço.AutoSize = true;
            this.lbl_Endereço.Location = new System.Drawing.Point(248, 106);
            this.lbl_Endereço.Name = "lbl_Endereço";
            this.lbl_Endereço.Size = new System.Drawing.Size(16, 16);
            this.lbl_Endereço.TabIndex = 32;
            this.lbl_Endereço.Text = "...";
            this.lbl_Endereço.Visible = false;
            // 
            // EndereçosSalvos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_Endereço);
            this.Controls.Add(this.bt_Voltar);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.lbl_EndereçosSalvos);
            this.Name = "EndereçosSalvos";
            this.Text = "EndereçosSalvos";
            this.Load += new System.EventHandler(this.EndereçosSalvos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bt_Voltar;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.Label lbl_EndereçosSalvos;
        private System.Windows.Forms.Label lbl_Endereço;
    }
}