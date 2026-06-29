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
    public partial class EndereçosSalvos : Form
    {
        public EndereçoMenu em;

        public EndereçosSalvos(EndereçoMenu em, List<Endereco> enderecos)
        {
            InitializeComponent();
            this.em = em;
        }
        public List<CartaoDeCredito> cartoes
        {
            get { return em.cartoes; }
        }
        public List<Form2.Pedido> pedidos
        {
            get { return em.pedidos; }
        }
        public List<Endereco> enderecos
        {
            get { return em.enderecos; }
        }

        public float Total
        {
            get { return em.Total; }
        }



        private void EndereçosSalvos_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < enderecos.Count; i++)
            {
                var end = enderecos[i];
                string enderecoTexto = $"\n" +
                    $"País: {end.Pais}\n" +
                    $"Estado: {end.Estado}\n" +
                    $"Cidade: {end.Cidade}\n" +
                    $"Rua: {end.Rua}\n" +
                    $"Complemento: {end.Complemento}\n" +
                    $"CEP: {end.CEP}";
                lbl_Endereço.Text = enderecoTexto;
            }

            if (lbl_Endereço.Text != "...")
            {
                lbl_Endereço.Visible = true;
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            
            

        }

        private void bt_Voltar_Click(object sender, EventArgs e)
        {
            this.Hide();
            em.Show();
        }

        private void bt_Confirmar_Click(object sender, EventArgs e)
        {
            FinalizarCompra fc = new FinalizarCompra(this);
            this.Hide();
            fc.Show();
        }
    }
}
