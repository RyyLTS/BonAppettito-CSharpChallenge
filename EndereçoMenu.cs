using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static C__Challenge.CadastroEndereço;
using static C__Challenge.Pagamento;

namespace C__Challenge
{
    public partial class EndereçoMenu : Form
    {
        public MétodosSalvos ms;
        public List<Endereco> enderecos {  get; set; }

        public EndereçoMenu(MétodosSalvos ms, List<CadastroEndereço.Endereco> enderecos)
        {
            InitializeComponent();
            this.ms = ms;
            this.enderecos = enderecos ?? new List<CadastroEndereço.Endereco>();
        }
        public List<CartaoDeCredito> cartoes
        {
            get { return ms.cartoes; }
        }
        public List<Form2.Pedido> pedidos
        {
            get { return ms.pedidos; }
        }
        public float Total
        {
            get { return ms.Total; }
        }

        private void pb_EndereçoSalvo_Click(object sender, EventArgs e)
        {
            this.Hide();
            EndereçosSalvos es = new EndereçosSalvos(this, enderecos);
            es.Show();
        }

        private void pn_Endereço_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl_EndereçoSalvo_Click(object sender, EventArgs e)
        {
            this.Hide();
            EndereçosSalvos es = new EndereçosSalvos(this, enderecos);
            es.Show();
        }

        private void pb_NovoEndereço_Click(object sender, EventArgs e)
        {
            this.Hide();
            CadastroEndereço ce = new CadastroEndereço(this);
            ce.Show();
        }

        private void lbl_mais_Click(object sender, EventArgs e)
        {
            this.Hide();
            CadastroEndereço ce = new CadastroEndereço(this);
            ce.Show();
        }

        private void lbl_NovoEndereço_Click(object sender, EventArgs e)
        {
            this.Hide();
            CadastroEndereço ce = new CadastroEndereço(this);
            ce.Show();
        }

        private void pn_NovoEndereço_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pb_EndereçoSalvo_MouseEnter(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = SystemColors.Highlight;
        }

        private void pb_EndereçoSalvo_MouseLeave(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = Color.GhostWhite;
        }

        private void pn_Endereço_MouseEnter(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = SystemColors.Highlight;
        }

        private void pn_Endereço_MouseLeave(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = Color.GhostWhite;
        }

        private void lbl_EndereçoSalvo_MouseEnter(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = SystemColors.Highlight;
        }

        private void lbl_EndereçoSalvo_MouseLeave(object sender, EventArgs e)
        {
            pn_Endereço.BackColor = Color.GhostWhite;
        }

        private void pb_NovoEndereço_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = SystemColors.Highlight;
        }

        private void pb_NovoEndereço_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = Color.GhostWhite;
        }

        private void lbl_mais_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = SystemColors.Highlight;
        }

        private void lbl_mais_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = Color.GhostWhite;
        }

        private void pn_NovoEndereço_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = SystemColors.Highlight;
        }

        private void pn_NovoEndereço_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = Color.GhostWhite;
        }

        private void lbl_NovoEndereço_MouseEnter(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = SystemColors.Highlight;
        }

        private void lbl_NovoEndereço_MouseLeave(object sender, EventArgs e)
        {
            pn_NovoEndereço.BackColor = Color.GhostWhite;
        }

        private void bt_Sair_Click(object sender, EventArgs e)
        {
            this.Hide();
            ms.Show();
        }

        private void EndereçoMenu_Load(object sender, EventArgs e)
        {

        }

        private void pn_Endereço_Click(object sender, EventArgs e)
        {
            this.Hide();
            EndereçosSalvos es = new EndereçosSalvos(this, enderecos);
            es.Show();
        }

        private void pn_NovoEndereço_Click(object sender, EventArgs e)
        {
            this.Hide();
            CadastroEndereço ce = new CadastroEndereço(this);
            ce.Show();
        }
    }
}
