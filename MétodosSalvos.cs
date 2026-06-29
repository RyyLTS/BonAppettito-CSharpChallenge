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
    public partial class MétodosSalvos : Form
    {
        public MenuPagamento mp;


        public MétodosSalvos(MenuPagamento mp)
        {
            InitializeComponent();
            this.mp = mp; 
        }
        public List<Endereco> enderecos = new List<Endereco>();
        public List<CartaoDeCredito> cartoes
        {
            get { return mp.cartoes; }
        }
       
        public List<Form2.Pedido> pedidos
        {
            get { return mp.pedidos; }
        }

        public float Total
        {
            get { return mp.Total; }
        }

        private void bt_Voltar_Click(object sender, EventArgs e)
        {
            this.Hide();
            mp.Show();
        }

        private void bt_Confirmar_Click(object sender, EventArgs e)
        {
            this.Hide();
            EndereçoMenu em = new EndereçoMenu(this, enderecos);
            em.Show();
        }

        private void MétodosSalvos_Load(object sender, EventArgs e)
        {
            lbl_MetodosSalvos.Visible = true;
            for (int i = 0; i < cartoes.Count; i++)
            {
                var car = cartoes[i];
                string carTexto = $"\n" +
                    $"Nome do Titular: {car.NomeCompleto}\n" +
                    $"Número: {car.NumeroDoCartao}\n" +
                    $"CVC: {car.CVC}\n" +
                    $"Vencimento: {car.DataDeVencimento}\n";
                lbl_Método.Text = carTexto;
            }

            if (lbl_Método.Text != "...")
            {
                lbl_Método.Visible = true;
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            lbl_Total.Text = Total.ToString();
        }

        private void lbl_Total_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Reais_Click(object sender, EventArgs e)
        {

        }

        private void lbl_MetodosSalvos_Click(object sender, EventArgs e)
        {

        }
    }
}
