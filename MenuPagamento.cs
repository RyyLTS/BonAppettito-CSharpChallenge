using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static C__Challenge.Pagamento;

namespace C__Challenge
{
    public partial class MenuPagamento : Form
    {
        public Form2 f2;
 
        public List<CartaoDeCredito> cartoes {  get; set; }
        public List<Form2.Pedido> pedidos {  get; set; }


        public MenuPagamento(Form2 f2, List<CartaoDeCredito> cartoes, List<Form2.Pedido> pedidos)
        {
            InitializeComponent();
            this.f2 = f2;
            this.cartoes = cartoes ?? new List<CartaoDeCredito>();
            this.pedidos = pedidos ?? new List<Form2.Pedido>();
        }

        public float Total
        {
            get { return f2.Total; }
        }

       

        private void MenuPagamento_Load(object sender, EventArgs e)
        {
            lbl_TotalPedido.Text = f2.Total.ToString();
        }

        private void pn_MétodoSalvo_Click(object sender, EventArgs e)
        {
            this.Hide();
            MétodosSalvos ms = new MétodosSalvos(this);
            ms.Show();
        }

        private void pb_MétodoSalvo_Click(object sender, EventArgs e)
        {
            this.Hide();
            MétodosSalvos ms = new MétodosSalvos(this);
            ms.Show();
        }

        private void lbl_MétodoSalvo_Click(object sender, EventArgs e)
        {
            this.Hide();
            MétodosSalvos ms = new MétodosSalvos(this);
            ms.Show();
        }

        private void pn_NovoMétodo_Click(object sender, EventArgs e)
        {
            this.Hide();
            Pagamento p = new Pagamento(this);
            p.Show();
        }

        private void pb_NovoMétodo_Click(object sender, EventArgs e)
        {
            this.Hide();
            Pagamento p = new Pagamento(this);
            p.Show();
        }

        private void lbl_NovoMétodo_Click(object sender, EventArgs e)
        {
            this.Hide();
            Pagamento p = new Pagamento(this);
            p.Show();
        }

        private void lbl_mais_Click(object sender, EventArgs e)
        {
            this.Hide();
            Pagamento p = new Pagamento(this);
            p.Show();
        }

        private void bt_Sair_Click(object sender, EventArgs e)
        {
            this.Hide();
            f2.Show();
        }

        private void pn_MétodoSalvo_MouseEnter(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = SystemColors.Highlight;
        }

        private void pn_MétodoSalvo_MouseLeave(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = Color.White;
        }

        private void pb_MétodoSalvo_MouseEnter(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = SystemColors.Highlight;
        }

        private void pb_MétodoSalvo_MouseLeave(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = Color.White;
        }

        private void lbl_MétodoSalvo_MouseEnter(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = SystemColors.Highlight;
        }

        private void lbl_MétodoSalvo_MouseLeave(object sender, EventArgs e)
        {
            pn_MétodoSalvo.BackColor = Color.White;
        }

        private void pn_NovoMétodo_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = SystemColors.Highlight;
        }

        private void pn_NovoMétodo_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = Color.White;
        }

        private void pb_NovoMétodo_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = SystemColors.Highlight;
        }

        private void pb_NovoMétodo_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = Color.White;
        }

        private void lbl_NovoMétodo_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = SystemColors.Highlight;
        }

        private void lbl_NovoMétodo_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoMétodo.BackColor = Color.White;
        }
    }
}
