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
    public partial class FinalizarCompra : Form
    {
        public EndereçosSalvos es;
        public float Desconto;
        public FinalizarCompra(EndereçosSalvos es)
        {
            InitializeComponent();
            this.es = es;
        }
        public float Total
        {
            get { return es.Total; }
        }
        public List<Endereco> enderecos
        {
            get { return es.enderecos; }
        }
        public List<Form2.Pedido> Pedidos
        {
            get { return es.pedidos; }
        }
        public List<CartaoDeCredito> cartoes
        {
            get { return es.cartoes; }
        }




        private void FinalizarCompra_Load(object sender, EventArgs e)
        {
            txt_Total.Text = Total.ToString();
            if (enderecos.Count > 0)
            {
                var end = enderecos[0];
                lbl_EndereçoEntrega.Text = $"" +
                    $"País: {end.Pais}\n" +
                    $"Estado: {end.Estado}\n" +
                    $"Cidade: {end.Cidade}\n" +
                    $"Rua: {end.Rua}\n" +
                    $"Complemento: {end.Complemento}\n" +
                    $"CEP: {end.CEP}";
            }
            else
            {
                lbl_EndereçoEntrega.Text = "Nenhum endereço disponível";
            }
            if (cartoes.Count > 0)
            {
                var car = cartoes[0];
                lbl_MétodoNome.Text = $"" +
                    $"Nome do Titular: {car.NomeCompleto}\n" +
                    $"Número: {car.NumeroDoCartao}\n" +
                    $"CVC: {car.CVC}\n" +
                    $"Vencimento: {car.DataDeVencimento}\n";
            }
            else
            {
                lbl_MétodoNome.Text = "Nenhum cartão disponível";
            }
            if (Pedidos.Count > 0)
            {
                foreach (var item in Pedidos)
                {
                    lbl_PedidoLista1.Text = "";
                    if (item.Late != null)
                    {
                        lbl_PedidoLista1.Text += item.Late.ToString()+ "\n";
                    }
                    if (item.Americano != null)
                    {
                        lbl_PedidoLista1.Text += item.Americano.ToString() + "\n";
                    }
                    if (item.Macchiato != null)
                    {
                        lbl_PedidoLista1.Text += item.Macchiato.ToString() + "\n";
                    }
                    if (item.Mocha != null)
                    {
                        lbl_PedidoLista1.Text += item.Mocha.ToString() + "\n";
                    }
                    if (item.Espresso != null)
                    {
                        lbl_PedidoLista1.Text += item.Espresso.ToString() + "\n";
                    }
                    if (item.Capuccino != null)
                    {
                        lbl_PedidoLista1.Text += item.Capuccino.ToString() + "\n";
                    }
                    if (item.Spaghetti != null)
                    {
                        lbl_PedidoLista1.Text += item.Spaghetti.ToString() + "\n";
                    }
                    if (item.Lasagna != null)
                    {
                        lbl_PedidoLista1.Text += item.Lasagna.ToString() + "\n";
                    }
                    if (item.Penne != null)
                    {
                        lbl_PedidoLista1.Text += item.Penne.ToString() + "\n";
                    }
                    if (item.fettuccine != null)
                    {
                        lbl_PedidoLista1.Text += item.fettuccine.ToString() + "\n";
                    }
                    if (item.Ravioli != null)
                    {
                        lbl_PedidoLista1.Text += item.Ravioli.ToString() + "\n";
                    }
                    if (item.Linguini != null)
                    {
                        lbl_PedidoLista1.Text += item.Linguini.ToString() + "\n";
                    }
                    if (item.Tagliatele != null)
                    {
                        lbl_PedidoLista1.Text += item.Tagliatele.ToString() + "\n";
                    }
                    if (item.Orecchiette != null)
                    {
                        lbl_PedidoLista1.Text += item.Orecchiette.ToString() + "\n";
                    }
                    if (item.Tiramisu != null)
                    {
                        lbl_PedidoLista1.Text += item.Tiramisu.ToString() + "\n";
                    }
                    if (item.Canoli != null)
                    {
                        lbl_PedidoLista1.Text += item.Canoli.ToString() + "\n";
                    }
                    if (item.Panna != null)
                    {
                        lbl_PedidoLista1.Text += item.Panna.ToString() + "\n";
                    }
                    if (item.Zabaglione != null)
                    {
                        lbl_PedidoLista1.Text += item.Zabaglione.ToString() + "\n";
                    }
                    if (item.Sfogliatella != null)
                    {
                        lbl_PedidoLista1.Text += item.Sfogliatella.ToString() + "\n";
                    }
                }

            }
       
            else
            {
                lbl_PedidoLista1.Text = "Nenhum pedido disponível";
            }
        }

        private void cb_Cupom5_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Cupom5.Checked == true)
            {
                Desconto = Total;
                cb_Cupom10.Checked = false;
                Desconto -= Desconto * 5 / 100;
                txt_Total.Text = Desconto.ToString();

            }
            else
            {
                txt_Total.Text = Total.ToString();
            }
        }

        private void cb_Cupom10_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Cupom10.Checked == true)
            {
                Desconto = Total;
                cb_Cupom5.Checked = false;
                Desconto -= Desconto * 10 / 100;
                txt_Total.Text = Desconto.ToString();
  
            }
            else
            {
                txt_Total.Text = Total.ToString();
            }
        }

        private void bt_Voltar_Click(object sender, EventArgs e)
        {
            this.Hide();
            es.Show();
        }
    }
}
