using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static C__Challenge.Cadastro2;

namespace C__Challenge
{
    public partial class RedefinirSenha : Form
    {
        public ConfirmarEmail ce;
        public Login l1;
        public List<Cadastro2.Usuario> usuarios { get; set; }
        public RedefinirSenha(ConfirmarEmail ce, List<Cadastro2.Usuario> usuarios)
        {
            InitializeComponent();
            this.ce = ce;
            this.usuarios = usuarios ?? new List<Cadastro2.Usuario>();
        }
    


        private void RedefinirSenha_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Botão confirmar

            if (txtNovaSenha.Text == txtConfirmarSenha.Text && txtNovaSenha.TextLength > 2)
            {
                usuarios[0].Senha = txtConfirmarSenha.Text;
                this.Hide();
                Login l1 = new Login(usuarios);
                l1.Show();
            }
            else if (txtNovaSenha.TextLength < 3)
            {
                MessageBox.Show("A senha deve conter 3 ou mais caracteres", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNovaSenha.Text = "";
                txtConfirmarSenha.Text = "";
                txtNovaSenha.Focus();
                lbl_Asterísco_Confirmar_Senha.ForeColor = Color.Red;
                lbl_Asterísco_Confirmar_Senha.Visible = true;
                lbl_Asterísco_Nova_Senha.ForeColor = Color.Red;
                lbl_Asterísco_Nova_Senha.Visible = true;

            }
            else if (txtNovaSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("As senhas não coincídem", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNovaSenha.Text = "";
                txtConfirmarSenha.Text = "";
                txtNovaSenha.Focus();
                lbl_Asterísco_Confirmar_Senha.ForeColor = Color.Red;
                lbl_Asterísco_Confirmar_Senha.Visible = true;
                lbl_Asterísco_Nova_Senha.ForeColor = Color.Red;
                lbl_Asterísco_Nova_Senha.Visible = true;
            }
            else if (lbl_MostrarForcaSenha.Text == "Aceitavel")
            {
                DialogResult d = MessageBox.Show("Senhas mais fortes matém sua conta mais segura\n" +
                    "Deseja continuar mesmo assim", "Aviso!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    this.Close();
                    l1.Show();
                }
            }
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (lbl_MostrarForcaSenha.Text == "Inaceitavel")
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (lbl_MostrarForcaSenha.Text == "Inaceitavel")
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Botão cancelar
            this.Hide(); 
            l1.Show();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            txtNovaSenha.BackColor = Color.GhostWhite;
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            txtNovaSenha.BackColor= Color.White;
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            txtConfirmarSenha.BackColor = Color.GhostWhite;
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            txtConfirmarSenha.BackColor = Color.White;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Botão de ocultar senha
            if (checkBox1.Checked == true)
            {
                txtNovaSenha.UseSystemPasswordChar = false;
                txtConfirmarSenha.UseSystemPasswordChar = false;
            }
            else
            {
                txtNovaSenha.UseSystemPasswordChar = true;
                txtConfirmarSenha.UseSystemPasswordChar = true;
            }
        }

        private void lbl_Asterísco_Nova_Senha_Click(object sender, EventArgs e)
        {

        }

        private void txtNovaSenha_KeyDown(object sender, KeyEventArgs e)
        {
            ChecaForcaSenha verifica = new ChecaForcaSenha();
            ChecaForcaSenha.ForcaDaSenha forca;
            forca = verifica.GetForcaDaSenha(txtNovaSenha.Text);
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

}
