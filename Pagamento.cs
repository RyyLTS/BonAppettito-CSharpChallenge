using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static C__Challenge.CadastroEndereço;

namespace C__Challenge
{
    public partial class Pagamento : Form
    {
        public MenuPagamento mp;
        public Form2 f2;
        public Pagamento(MenuPagamento mp)
        {
            InitializeComponent();
            this.mp = mp;
            f2 = mp.f2;
        }

        public List<CartaoDeCredito> cartoes = new List<CartaoDeCredito>();

        public class CartaoDeCredito
        {
            public string NumeroDoCartao { get; set; }
            public string CVC { get; set; }
            public string NomeCompleto { get; set; }
            public string DataDeVencimento { get; set; }
        }


        public void validação()
        {
            if (txtNome.TextLength < 1 || txtNumCartao.TextLength < 1
            || txtCVV.TextLength < 1 || txtVencimento.TextLength < 1)
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
            else
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //botão confirmar


            
            string nome = txtNome.Text;
            string numero = txtNumCartao.Text;
            string validade = txtVencimento.Text;
            string cvv = txtCVV.Text;

            bt_Confirmar.Enabled = false;
            lbl_NomeDoTitularInválido.Visible = false;
            lbl_NumCartãoInválido.Visible = false;
            lbl_VencimentoInválido.Visible = false;
            lbl_CVVInválido.Visible = false;

            if (nome.Length > 5 && numero.Length > 15 &
                validade.Length > 4 && cvv.Length > 2) 
            {
                MessageBox.Show("Método de pagamento salvo com sucesso!", "Sucesso!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CartaoDeCredito c = new CartaoDeCredito
                {
                    NomeCompleto = txtNome.Text,
                    NumeroDoCartao = txtNumCartao.Text,
                    DataDeVencimento = txtVencimento.Text,
                    CVC = txtCVV.Text
                };
                cartoes.Add(c);
                this.Hide();
                MenuPagamento mp = new MenuPagamento(f2, cartoes, this.mp.pedidos);
                mp.Show();
            }
            else
            {
                if (nome.Length <= 5)
                {
                    txtNome.Focus();
                    lbl_NomeDoTitularInválido.Visible = true;
                    
                }
                else if (numero.Length <= 15)
                {
                    txtNumCartao.Focus();
                    lbl_NumCartãoInválido.Visible = true;
                }
                else if (validade.Length <= 6)
                {
                    txtVencimento.Focus();
                    lbl_VencimentoInválido.Visible = true;
                }
                else if (cvv.Length <= 2)
                {
                    txtCVV.Focus();
                    lbl_CVVInválido.Visible = true;
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Botão voltar
            this.Hide();
            mp.Show();
        }

        private void Pagamento_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            validação();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            validação();
        }

        private void txtNumCartao_TextChanged(object sender, EventArgs e)
        {
            validação();
        }

        private void txtVencimento_TextChanged(object sender, EventArgs e)
        {
            validação();
        }

        private void txtCVV_TextChanged(object sender, EventArgs e)
        {
            validação();
        }


        private void textBox1_Enter(object sender, EventArgs e)
        {
            txtNome.BackColor = Color.GhostWhite;
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            txtNome.BackColor = Color.White;
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            txtNumCartao.BackColor = Color.GhostWhite;
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            txtNumCartao.BackColor = Color.White;
        }


        private void txtVencimento_Enter(object sender, EventArgs e)
        {
            txtVencimento.BackColor = Color.GhostWhite;
        }

        private void txtVencimento_Leave(object sender, EventArgs e)
        {
            txtVencimento.BackColor = Color.White;
        }

        private void txtCVV_Enter(object sender, EventArgs e)
        {
            txtCVV.BackColor = Color.GhostWhite;
        }

        private void txtCVV_Leave(object sender, EventArgs e)
        {
            txtCVV.BackColor = Color.White;
        }

        private void txtNumCartao_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if (!char.IsNumber(e.KeyChar) && tecla != 8)
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas números!");
            }
        }

        private void txtNumTelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if (!char.IsNumber(e.KeyChar) && tecla != 8)
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas números!");
            }
        }

        private void txtVencimento_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if (!char.IsNumber(e.KeyChar) && tecla != 8)
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas números!");
            }
        }

        private void txtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if (!char.IsNumber(e.KeyChar) && tecla != 8)
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas números!");
            }
        }

        private void txtNome_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if (!char.IsLetter(e.KeyChar) && tecla != 8 && e.KeyChar != (char)Keys.Space)
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas Letras!");
            }
        }
    }
}
