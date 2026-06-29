namespace C__Challenge
{
    partial class FinalizarCompra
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
            this.lbl_Total = new System.Windows.Forms.Label();
            this.lbl_FinalizarCompra = new System.Windows.Forms.Label();
            this.cb_Cupom5 = new System.Windows.Forms.CheckBox();
            this.cb_Cupom10 = new System.Windows.Forms.CheckBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txt_Total = new System.Windows.Forms.TextBox();
            this.bt_Voltar = new System.Windows.Forms.Button();
            this.bt_Finalizar = new System.Windows.Forms.Button();
            this.lbl_Endereço = new System.Windows.Forms.Label();
            this.lbl_EndereçoEntrega = new System.Windows.Forms.Label();
            this.lbl_MétodoNome = new System.Windows.Forms.Label();
            this.lbl_Método = new System.Windows.Forms.Label();
            this.lbl_Pedido = new System.Windows.Forms.Label();
            this.lbl_PedidoLista1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Total
            // 
            this.lbl_Total.AccessibleDescription = "Texto";
            this.lbl_Total.AccessibleName = "Valor do pedido";
            this.lbl_Total.AutoSize = true;
            this.lbl_Total.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total.Location = new System.Drawing.Point(544, 326);
            this.lbl_Total.Name = "lbl_Total";
            this.lbl_Total.Size = new System.Drawing.Size(121, 32);
            this.lbl_Total.TabIndex = 26;
            this.lbl_Total.Text = "Total R$";
            // 
            // lbl_FinalizarCompra
            // 
            this.lbl_FinalizarCompra.AccessibleDescription = "Título";
            this.lbl_FinalizarCompra.AccessibleName = "Finalizar Compra";
            this.lbl_FinalizarCompra.AutoSize = true;
            this.lbl_FinalizarCompra.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_FinalizarCompra.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_FinalizarCompra.Location = new System.Drawing.Point(235, 30);
            this.lbl_FinalizarCompra.Name = "lbl_FinalizarCompra";
            this.lbl_FinalizarCompra.Size = new System.Drawing.Size(323, 46);
            this.lbl_FinalizarCompra.TabIndex = 27;
            this.lbl_FinalizarCompra.Text = "Finalizar Compra";
            // 
            // cb_Cupom5
            // 
            this.cb_Cupom5.AccessibleDescription = "Caixa de seleção";
            this.cb_Cupom5.AccessibleName = "Cupom 5%";
            this.cb_Cupom5.AutoSize = true;
            this.cb_Cupom5.Location = new System.Drawing.Point(687, 260);
            this.cb_Cupom5.Name = "cb_Cupom5";
            this.cb_Cupom5.Size = new System.Drawing.Size(94, 20);
            this.cb_Cupom5.TabIndex = 28;
            this.cb_Cupom5.Text = "Cupom 5%";
            this.cb_Cupom5.UseVisualStyleBackColor = true;
            this.cb_Cupom5.CheckedChanged += new System.EventHandler(this.cb_Cupom5_CheckedChanged);
            // 
            // cb_Cupom10
            // 
            this.cb_Cupom10.AccessibleDescription = "Caixa de seleção";
            this.cb_Cupom10.AccessibleName = "Cupom 10%";
            this.cb_Cupom10.AutoSize = true;
            this.cb_Cupom10.Location = new System.Drawing.Point(687, 286);
            this.cb_Cupom10.Name = "cb_Cupom10";
            this.cb_Cupom10.Size = new System.Drawing.Size(101, 20);
            this.cb_Cupom10.TabIndex = 29;
            this.cb_Cupom10.Text = "Cupom 10%";
            this.cb_Cupom10.UseVisualStyleBackColor = true;
            this.cb_Cupom10.CheckedChanged += new System.EventHandler(this.cb_Cupom10_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::C__Challenge.Properties.Resources.cupom_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(668, 191);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 63);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // txt_Total
            // 
            this.txt_Total.AccessibleDescription = "Texto";
            this.txt_Total.AccessibleName = "Valor do pedido";
            this.txt_Total.BackColor = System.Drawing.Color.OldLace;
            this.txt_Total.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Total.Location = new System.Drawing.Point(671, 327);
            this.txt_Total.MaxLength = 4;
            this.txt_Total.Name = "txt_Total";
            this.txt_Total.Size = new System.Drawing.Size(85, 31);
            this.txt_Total.TabIndex = 31;
            this.txt_Total.Text = "00,00";
            // 
            // bt_Voltar
            // 
            this.bt_Voltar.AccessibleDescription = "Botão ";
            this.bt_Voltar.AccessibleName = "Voltar";
            this.bt_Voltar.BackColor = System.Drawing.Color.White;
            this.bt_Voltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Voltar.Location = new System.Drawing.Point(15, 372);
            this.bt_Voltar.Name = "bt_Voltar";
            this.bt_Voltar.Size = new System.Drawing.Size(219, 45);
            this.bt_Voltar.TabIndex = 31;
            this.bt_Voltar.Text = "Voltar";
            this.bt_Voltar.UseVisualStyleBackColor = false;
            this.bt_Voltar.Click += new System.EventHandler(this.bt_Voltar_Click);
            // 
            // bt_Finalizar
            // 
            this.bt_Finalizar.AccessibleDescription = "Botão ";
            this.bt_Finalizar.AccessibleName = "Finalizar Compra";
            this.bt_Finalizar.BackColor = System.Drawing.SystemColors.Highlight;
            this.bt_Finalizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Finalizar.Location = new System.Drawing.Point(569, 372);
            this.bt_Finalizar.Name = "bt_Finalizar";
            this.bt_Finalizar.Size = new System.Drawing.Size(219, 45);
            this.bt_Finalizar.TabIndex = 30;
            this.bt_Finalizar.Text = "Finalizar compra";
            this.bt_Finalizar.UseVisualStyleBackColor = false;
            // 
            // lbl_Endereço
            // 
            this.lbl_Endereço.AccessibleDescription = "Texto";
            this.lbl_Endereço.AccessibleName = "Endereço";
            this.lbl_Endereço.AutoSize = true;
            this.lbl_Endereço.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Endereço.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Endereço.Location = new System.Drawing.Point(12, 107);
            this.lbl_Endereço.Name = "lbl_Endereço";
            this.lbl_Endereço.Size = new System.Drawing.Size(69, 16);
            this.lbl_Endereço.TabIndex = 34;
            this.lbl_Endereço.Text = "Endereço:";
            // 
            // lbl_EndereçoEntrega
            // 
            this.lbl_EndereçoEntrega.AccessibleDescription = "Texto";
            this.lbl_EndereçoEntrega.AccessibleName = "Endereço da entrega";
            this.lbl_EndereçoEntrega.AutoSize = true;
            this.lbl_EndereçoEntrega.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_EndereçoEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EndereçoEntrega.Location = new System.Drawing.Point(12, 123);
            this.lbl_EndereçoEntrega.Name = "lbl_EndereçoEntrega";
            this.lbl_EndereçoEntrega.Size = new System.Drawing.Size(16, 16);
            this.lbl_EndereçoEntrega.TabIndex = 35;
            this.lbl_EndereçoEntrega.Text = "...";
            // 
            // lbl_MétodoNome
            // 
            this.lbl_MétodoNome.AccessibleDescription = "Texto";
            this.lbl_MétodoNome.AccessibleName = "Seu método de pagamento";
            this.lbl_MétodoNome.AutoSize = true;
            this.lbl_MétodoNome.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_MétodoNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MétodoNome.Location = new System.Drawing.Point(475, 123);
            this.lbl_MétodoNome.Name = "lbl_MétodoNome";
            this.lbl_MétodoNome.Size = new System.Drawing.Size(16, 16);
            this.lbl_MétodoNome.TabIndex = 37;
            this.lbl_MétodoNome.Text = "...";
            // 
            // lbl_Método
            // 
            this.lbl_Método.AccessibleDescription = "Texto";
            this.lbl_Método.AccessibleName = "Método de pagamento";
            this.lbl_Método.AutoSize = true;
            this.lbl_Método.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Método.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Método.Location = new System.Drawing.Point(475, 107);
            this.lbl_Método.Name = "lbl_Método";
            this.lbl_Método.Size = new System.Drawing.Size(56, 16);
            this.lbl_Método.TabIndex = 36;
            this.lbl_Método.Text = "Método:";
            // 
            // lbl_Pedido
            // 
            this.lbl_Pedido.AccessibleDescription = "Texto";
            this.lbl_Pedido.AccessibleName = "Pedido";
            this.lbl_Pedido.AutoSize = true;
            this.lbl_Pedido.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_Pedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Pedido.Location = new System.Drawing.Point(240, 107);
            this.lbl_Pedido.Name = "lbl_Pedido";
            this.lbl_Pedido.Size = new System.Drawing.Size(54, 16);
            this.lbl_Pedido.TabIndex = 38;
            this.lbl_Pedido.Text = "Pedido:";
            // 
            // lbl_PedidoLista1
            // 
            this.lbl_PedidoLista1.AccessibleDescription = "Texto";
            this.lbl_PedidoLista1.AccessibleName = "Pedido";
            this.lbl_PedidoLista1.AutoSize = true;
            this.lbl_PedidoLista1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lbl_PedidoLista1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PedidoLista1.Location = new System.Drawing.Point(245, 123);
            this.lbl_PedidoLista1.Name = "lbl_PedidoLista1";
            this.lbl_PedidoLista1.Size = new System.Drawing.Size(16, 16);
            this.lbl_PedidoLista1.TabIndex = 41;
            this.lbl_PedidoLista1.Text = "...";
            // 
            // FinalizarCompra
            // 
            this.AccessibleDescription = "Menu";
            this.AccessibleName = "Finalizar Compra";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_PedidoLista1);
            this.Controls.Add(this.lbl_Pedido);
            this.Controls.Add(this.lbl_MétodoNome);
            this.Controls.Add(this.lbl_Método);
            this.Controls.Add(this.lbl_EndereçoEntrega);
            this.Controls.Add(this.lbl_Endereço);
            this.Controls.Add(this.bt_Finalizar);
            this.Controls.Add(this.bt_Voltar);
            this.Controls.Add(this.txt_Total);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cb_Cupom10);
            this.Controls.Add(this.cb_Cupom5);
            this.Controls.Add(this.lbl_FinalizarCompra);
            this.Controls.Add(this.lbl_Total);
            this.Name = "FinalizarCompra";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FinalizarCompra";
            this.Load += new System.EventHandler(this.FinalizarCompra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Total;
        private System.Windows.Forms.Label lbl_FinalizarCompra;
        private System.Windows.Forms.CheckBox cb_Cupom5;
        private System.Windows.Forms.CheckBox cb_Cupom10;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txt_Total;
        private System.Windows.Forms.Button bt_Voltar;
        private System.Windows.Forms.Button bt_Finalizar;
        private System.Windows.Forms.Label lbl_Endereço;
        private System.Windows.Forms.Label lbl_EndereçoEntrega;
        private System.Windows.Forms.Label lbl_MétodoNome;
        private System.Windows.Forms.Label lbl_Método;
        private System.Windows.Forms.Label lbl_Pedido;
        private System.Windows.Forms.Label lbl_PedidoLista1;
    }
}