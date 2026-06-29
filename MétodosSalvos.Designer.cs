namespace C__Challenge
{
    partial class MétodosSalvos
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
            this.lbl_MetodosSalvos = new System.Windows.Forms.Label();
            this.bt_Confirmar = new System.Windows.Forms.Button();
            this.bt_Voltar = new System.Windows.Forms.Button();
            this.lbl_Total = new System.Windows.Forms.Label();
            this.lbl_Reais = new System.Windows.Forms.Label();
            this.lbl_Método = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_MetodosSalvos
            // 
            this.lbl_MetodosSalvos.AccessibleDescription = "Título";
            this.lbl_MetodosSalvos.AccessibleName = "Método de pagamento salvo";
            this.lbl_MetodosSalvos.AutoSize = true;
            this.lbl_MetodosSalvos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_MetodosSalvos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MetodosSalvos.Location = new System.Drawing.Point(125, 28);
            this.lbl_MetodosSalvos.Name = "lbl_MetodosSalvos";
            this.lbl_MetodosSalvos.Size = new System.Drawing.Size(523, 46);
            this.lbl_MetodosSalvos.TabIndex = 20;
            this.lbl_MetodosSalvos.Text = "Método de pagamento salvo";
            this.lbl_MetodosSalvos.Click += new System.EventHandler(this.lbl_MetodosSalvos_Click);
            // 
            // bt_Confirmar
            // 
            this.bt_Confirmar.AccessibleDescription = "Botão ";
            this.bt_Confirmar.AccessibleName = "Confirmar";
            this.bt_Confirmar.BackColor = System.Drawing.Color.White;
            this.bt_Confirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Confirmar.Enabled = false;
            this.bt_Confirmar.Location = new System.Drawing.Point(407, 359);
            this.bt_Confirmar.Name = "bt_Confirmar";
            this.bt_Confirmar.Size = new System.Drawing.Size(219, 45);
            this.bt_Confirmar.TabIndex = 23;
            this.bt_Confirmar.Text = "Confirmar";
            this.bt_Confirmar.UseVisualStyleBackColor = false;
            this.bt_Confirmar.Click += new System.EventHandler(this.bt_Confirmar_Click);
            // 
            // bt_Voltar
            // 
            this.bt_Voltar.AccessibleDescription = "Botão ";
            this.bt_Voltar.AccessibleName = "Voltar";
            this.bt_Voltar.BackColor = System.Drawing.Color.White;
            this.bt_Voltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Voltar.Location = new System.Drawing.Point(133, 359);
            this.bt_Voltar.Name = "bt_Voltar";
            this.bt_Voltar.Size = new System.Drawing.Size(219, 45);
            this.bt_Voltar.TabIndex = 24;
            this.bt_Voltar.Text = "Voltar";
            this.bt_Voltar.UseVisualStyleBackColor = false;
            this.bt_Voltar.Click += new System.EventHandler(this.bt_Voltar_Click);
            // 
            // lbl_Total
            // 
            this.lbl_Total.AccessibleDescription = "Texto";
            this.lbl_Total.AccessibleName = "Valor do pedido";
            this.lbl_Total.AutoSize = true;
            this.lbl_Total.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total.Location = new System.Drawing.Point(682, 292);
            this.lbl_Total.Name = "lbl_Total";
            this.lbl_Total.Size = new System.Drawing.Size(64, 46);
            this.lbl_Total.TabIndex = 25;
            this.lbl_Total.Text = "00";
            this.lbl_Total.Click += new System.EventHandler(this.lbl_Total_Click);
            // 
            // lbl_Reais
            // 
            this.lbl_Reais.AccessibleDescription = "Texto";
            this.lbl_Reais.AccessibleName = "Reais";
            this.lbl_Reais.AutoSize = true;
            this.lbl_Reais.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Reais.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Reais.Location = new System.Drawing.Point(603, 292);
            this.lbl_Reais.Name = "lbl_Reais";
            this.lbl_Reais.Size = new System.Drawing.Size(71, 46);
            this.lbl_Reais.TabIndex = 26;
            this.lbl_Reais.Text = "R$";
            this.lbl_Reais.Click += new System.EventHandler(this.lbl_Reais_Click);
            // 
            // lbl_Método
            // 
            this.lbl_Método.AccessibleDescription = "Texto";
            this.lbl_Método.AccessibleName = "Seu método de pagamento";
            this.lbl_Método.AutoSize = true;
            this.lbl_Método.Location = new System.Drawing.Point(133, 118);
            this.lbl_Método.Name = "lbl_Método";
            this.lbl_Método.Size = new System.Drawing.Size(16, 16);
            this.lbl_Método.TabIndex = 27;
            this.lbl_Método.Text = "...";
            this.lbl_Método.Visible = false;
            // 
            // MétodosSalvos
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Métodos de pagamento salvos";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_Método);
            this.Controls.Add(this.lbl_Reais);
            this.Controls.Add(this.lbl_Total);
            this.Controls.Add(this.bt_Voltar);
            this.Controls.Add(this.bt_Confirmar);
            this.Controls.Add(this.lbl_MetodosSalvos);
            this.MaximizeBox = false;
            this.Name = "MétodosSalvos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MétodosSalvos";
            this.Load += new System.EventHandler(this.MétodosSalvos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_MetodosSalvos;
        private System.Windows.Forms.Button bt_Confirmar;
        private System.Windows.Forms.Button bt_Voltar;
        private System.Windows.Forms.Label lbl_Total;
        private System.Windows.Forms.Label lbl_Reais;
        private System.Windows.Forms.Label lbl_Método;
    }
}