using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__Challenge
{
    public partial class Cadastro2 : Form
    {
        int valEmail = 0;
        int valSenha = 0;
        int valCPF = 0;
        int valNome = 0;

        public Login l1;
        public Cadastro2(Login l1)
        {
            InitializeComponent();
            this.l1 = l1;
        }

        public List<Usuario> usuarios = new List<Usuario>();

        public class Usuario
        {

            public string Email { get; set; }
            public string Senha { get; set; }
            public string CPF { get; set; }
            public string Nome { get; set; }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Usuario u1 = new Usuario();
            u1.Nome = txt_Nome.Text;
            u1.Email = txtEmail.Text;
            u1.Senha = txtSenha.Text;
            u1.CPF = txt_CPF.Text;
            usuarios.Add(u1);
            Login l1 = new Login(usuarios);
            l1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            Login f1 = new Login(usuarios);
            f1.Show();
            this.Hide();
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.GhostWhite;
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.White;
        }

        private void txtSenha_Enter(object sender, EventArgs e)
        {
            txtSenha.BackColor = Color.GhostWhite;
        }

        private void txtSenha_Leave(object sender, EventArgs e)
        {
            txtSenha.BackColor = Color.White;
        }

        private void txtConfirmarSenha_Enter(object sender, EventArgs e)
        {
            txtConfirmarSenha.BackColor = Color.GhostWhite;

        }

        private void txtConfirmarSenha_Leave(object sender, EventArgs e)
        {
            txtConfirmarSenha.BackColor = Color.White;
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtSenha.UseSystemPasswordChar = false;
                txtConfirmarSenha.UseSystemPasswordChar = false;
            }
            else
            {
                txtSenha.UseSystemPasswordChar = true;
                txtConfirmarSenha.UseSystemPasswordChar = true;
            }

        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

            foreach (var c in txtEmail.Text)
            {
                if (c == '@' && txtEmail.TextLength > 6)
                {
                    valEmail = 1;
                    lbl_EmailInválido.Visible = false;
                    break;
                }
                else
                {
                    valEmail = 0;
                    lbl_EmailInválido.Visible = true;
                }
            }
            if (valEmail == 1 && valSenha == 1 && valCPF == 1 && valNome == 1)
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

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            if (lbl_MostrarForcaSenha.Text == "Inaceitavel" || lbl_MostrarForcaSenha.Text == "Fraca" ||
                 txtSenha.Text != txtConfirmarSenha.Text || txtSenha.TextLength < 9)
            {
                valSenha = 0;
                lbl_ConfirmaçãoInválida.Visible = true;
            }
            else
            {
                valSenha = 1;
                lbl_ConfirmaçãoInválida.Visible = false;
            }
            if (valEmail == 1 && valSenha == 1 && valCPF == 1 && valNome == 1)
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

        private void txtConfirmarSenha_TextChanged(object sender, EventArgs e)
        {
            if (lbl_MostrarForcaSenha.Text == "Inaceitavel" || lbl_MostrarForcaSenha.Text == "Fraca" ||
               txtSenha.Text != txtConfirmarSenha.Text)
            {
                valSenha = 0;
                lbl_ConfirmaçãoInválida.Visible = true;
            }
            else
            {
                valSenha = 1;
                lbl_ConfirmaçãoInválida.Visible = false;
            }
            if (valEmail == 1 && valSenha == 1 && valCPF == 1 && valNome == 1)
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

        private void txt_CPF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txt_CPF_TextChanged(object sender, EventArgs e)
        {
            List<char> CpfNumeros = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            foreach (var c in txt_CPF.Text)
            {
                for (int i = 0; i < CpfNumeros.Count; i++)
                {
                    if (c == CpfNumeros[i])
                    {
                        valCPF = 1;
                        lbl_CpfInválido.Visible = false;
                        break;
                    }
                    else
                    {
                        valCPF = 0;
                        lbl_CpfInválido.Visible = true;
                    }
                }
            }
            if (valEmail == 1 && valSenha == 1 && valCPF == 1 && valNome == 1)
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

        private void txt_CPF_Enter(object sender, EventArgs e)
        {
            txt_CPF.BackColor = Color.GhostWhite;
        }

        private void txt_CPF_Leave(object sender, EventArgs e)
        {
            txt_CPF.BackColor = Color.White;
        }

        private void txt_Nome_Enter(object sender, EventArgs e)
        {
            txt_Nome.BackColor = Color.GhostWhite;
        }

        private void txt_Nome_Leave(object sender, EventArgs e)
        {
            txt_Nome.BackColor = Color.White;
        }

        private void txt_Nome_TextChanged(object sender, EventArgs e)
        {
            if (txt_Nome.TextLength > 2)
            {
                valNome = 1;
            }
            else
            {
                valNome = 0;
            }
            if (valEmail == 1 && valSenha == 1 && valCPF == 1 && valNome == 1)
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



        public class ChecaForcaSenha
        {

            public enum ForcaDaSenha
            {
                Inaceitavel,
                Fraca,
                Aceitavel,
                Forte,
                Segura
            }

            public int geraPontosSenha(string senha)
            {
                if (senha == null) return 0;
                int pontosPorTamanho = GetPontoPorTamanho(senha);
                int pontosPorMinusculas = GetPontoPorMinusculas(senha);
                int pontosPorMaiusculas = GetPontoPorMaiusculas(senha);
                int pontosPorDigitos = GetPontoPorDigitos(senha);
                int pontosPorSimbolos = GetPontoPorSimbolos(senha);
                int pontosPorRepeticao = GetPontoPorRepeticao(senha);
                return pontosPorTamanho + pontosPorMinusculas + pontosPorMaiusculas + pontosPorDigitos + pontosPorSimbolos - pontosPorRepeticao;
            }

            private int GetPontoPorTamanho(string senha)
            {
                return Math.Min(10, senha.Length) * 7;
            }

            private int GetPontoPorMinusculas(string senha)
            {
                int rawplacar = senha.Length - Regex.Replace(senha, "[a-z]", "").Length;
                return Math.Min(2, rawplacar) * 5;
            }

            private int GetPontoPorMaiusculas(string senha)
            {
                int rawplacar = senha.Length - Regex.Replace(senha, "[A-Z]", "").Length;
                return Math.Min(2, rawplacar) * 5;
            }

            private int GetPontoPorDigitos(string senha)
            {
                int rawplacar = senha.Length - Regex.Replace(senha, "[0-9]", "").Length;
                return Math.Min(2, rawplacar) * 6;
            }

            private int GetPontoPorSimbolos(string senha)
            {
                int rawplacar = Regex.Replace(senha, "[a-zA-Z0-9]", "").Length;
                return Math.Min(2, rawplacar) * 5;
            }

            private int GetPontoPorRepeticao(string senha)
            {
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"(\w).\1");
                bool repete = regex.IsMatch(senha);
                if (repete)
                {
                    return 30;
                }
                else
                {
                    return 0;
                }
            }


            public ForcaDaSenha GetForcaDaSenha(string senha)
            {
                int placar = geraPontosSenha(senha);

                if (placar < 50)
                    return ForcaDaSenha.Inaceitavel;
                else if (placar < 60)
                    return ForcaDaSenha.Fraca;
                else if (placar < 80)
                    return ForcaDaSenha.Aceitavel;
                else if (placar < 100)
                    return ForcaDaSenha.Forte;
                else
                    return ForcaDaSenha.Segura;
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            ChecaForcaSenha verifica = new ChecaForcaSenha();
            ChecaForcaSenha.ForcaDaSenha forca;
            forca = verifica.GetForcaDaSenha(txtSenha.Text);
            lbl_MostrarForcaSenha.Text = forca.ToString();

            if (lbl_MostrarForcaSenha.Text == "Inaceitavel" | lbl_MostrarForcaSenha.Text == "Fraca")
            {
                lbl_MostrarForcaSenha.ForeColor = Color.Red;
            }
            if (lbl_MostrarForcaSenha.Text == "Aceitavel")
            {
                lbl_MostrarForcaSenha.ForeColor = Color.Blue;
            }
            if (lbl_MostrarForcaSenha.Text == "Forte" | lbl_MostrarForcaSenha.Text == "Segura")
            {
                lbl_MostrarForcaSenha.ForeColor = Color.Green;
            }
        }


    }
}
    










