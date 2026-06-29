using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static C__Challenge.Cadastro2;

namespace C__Challenge
{
    public partial class CadastroEndereço : Form
    {
        private EndereçoMenu em;
        private MétodosSalvos ms;

        private int valCep = 0;
        private int valPais = 0;
        private int valEstado = 0;
        private int valCidade = 0;
        private int valRua = 0;
        public CadastroEndereço(EndereçoMenu em)
        {
            InitializeComponent();
            this.em = em;
            ms = em.ms;
        }

        public List<Endereco> enderecos = new List<Endereco>();
        public class Endereco
        {
            public string Pais { get; set; }
            public string CEP { get; set; }
            public string Cidade { get; set; }
            public string Estado { get; set; }
            public string Rua { get; set; }
            public string Complemento { get; set; }
        }


        private void txt_País_Enter(object sender, EventArgs e)
        {
            txt_País.BackColor = Color.GhostWhite;
        }

        private void txt_Estado_Enter(object sender, EventArgs e)
        {
            txt_Estado.BackColor = Color.GhostWhite;
        }

        private void txt_Cidade_Enter(object sender, EventArgs e)
        {
            txt_Cidade.BackColor = Color.GhostWhite;
        }

        private void txt_Rua_Enter(object sender, EventArgs e)
        {
            txt_Rua.BackColor = Color.GhostWhite;
        }

        private void txt_Complemento_Enter(object sender, EventArgs e)
        {
            txt_Complemento.BackColor = Color.GhostWhite;
        }


        private void txt_País_Leave(object sender, EventArgs e)
        {
            txt_País.BackColor = Color.White;
        }

        private void txt_Estado_Leave(object sender, EventArgs e)
        {
            txt_Estado.BackColor = Color.White;
        }

        private void txt_Cidade_Leave(object sender, EventArgs e)
        {
            txt_Cidade.BackColor = Color.White;
        }

        private void txt_Rua_Leave(object sender, EventArgs e)
        {
            txt_Rua.BackColor = Color.White;
        }

        private void txt_Complemento_Leave(object sender, EventArgs e)
        {
            txt_Complemento.BackColor = Color.White;
        }

        private void Mtxt_Cep_Enter(object sender, EventArgs e)
        {
            txt_Cep.BackColor = Color.GhostWhite;
        }

        private void Mtxt_Cep_Leave(object sender, EventArgs e)
        {
            txt_Cep.BackColor = Color.White;
        }

        private void txt_País_TextChanged(object sender, EventArgs e)
        {
            if (txt_País.TextLength > 1)
            {
                valPais = 1;
            }
            else
            {
                valPais = 0;
            }
            if (valPais == 1 && valEstado == 1 && valCidade == 1 && valRua == 1 && valCep == 1)
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
        }

        private void txt_Estado_TextChanged(object sender, EventArgs e)
        {
            if (txt_Estado.TextLength > 1)
            {
                valEstado = 1;
            }
            else
            {
                valEstado = 0;
            }
            if (valPais == 1 && valEstado == 1 && valCidade == 1 && valRua == 1 && valCep == 1)
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
        }

        private void txt_Cidade_TextChanged(object sender, EventArgs e)
        {
            if (txt_Cidade.TextLength > 1)
            {
                valCidade = 1;
            }
            else
            {
                valCidade = 0;
            }
            if (valPais == 1 && valEstado == 1 && valCidade == 1 && valRua == 1 && valCep == 1)
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
        }

        private void txt_Rua_TextChanged(object sender, EventArgs e)
        {
            if (txt_Rua.TextLength > 1)
            {
                valRua = 1;
            }
            else
            {
                valRua = 0;
            }
            if (valPais == 1 && valEstado == 1 && valCidade == 1 && valRua == 1 && valCep == 1)
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
        }

        private void bt_Confirmar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Endereço salvo com sucesso!", "Sucesso!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            Endereco end = new Endereco
            {
                Pais = txt_País.Text,
                Estado = txt_Estado.Text,
                Cidade = txt_Cidade.Text,
                Rua = txt_Rua.Text,
                Complemento = txt_Complemento.Text,
                CEP = txt_Cep.Text
            };

            enderecos.Add(end);
            this.Hide();
            EndereçoMenu em = new EndereçoMenu(ms, enderecos);
            em.Show();
        }


            private void bt_Cancelar_Click(object sender, EventArgs e)
            {
                this.Hide();
                em.Show();          
            }

        private void txt_Cep_TextChanged_1(object sender, EventArgs e)
        {

            List<char> CepNumeros = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            foreach (var c in txt_Cep.Text)
            {

                for (int i = 0; i < CepNumeros.Count; i++)
                {
                    if (c == CepNumeros[i])
                    {
                        valCep = 1;
                        lbl_CepInválido.Visible = false;
                        break;
                    }
                    else
                    {
                        valCep = 0;
                        lbl_CepInválido.Visible = true;
                    }
                }
            }
            if (valPais == 1 && valEstado == 1 && valCidade == 1 && valRua == 1 && valCep == 1)
            {
                bt_Confirmar.Enabled = true;
                bt_Confirmar.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_Confirmar.Enabled = false;
                bt_Confirmar.BackColor = Color.GhostWhite;
            }
        }

        private void CadastroEndereço_Load(object sender, EventArgs e)
        {

        }
    }
}
