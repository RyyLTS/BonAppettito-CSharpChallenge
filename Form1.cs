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
using static C__Challenge.Form2;

namespace C__Challenge
{
    public partial class Login : Form
    {
        public List<Cadastro2.Usuario> usuarios { get; set; }

        public Login(List<Cadastro2.Usuario> usuarios)
        {
            InitializeComponent();
            this.usuarios = usuarios ?? new List<Cadastro2.Usuario>();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConfirmarEmail ce = new ConfirmarEmail(this, usuarios);
            ce.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Cadastro2 c = new Cadastro2(this);
            c.Show();
        }



        private void textBox1_Enter(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.GhostWhite;
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.White;
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            txtSenha.BackColor = Color.GhostWhite;
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            txtSenha.BackColor = Color.White;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (botaoVerSenha.Checked == true)
            {
                txtSenha.UseSystemPasswordChar = false;
            }
            else
            {
                txtSenha.UseSystemPasswordChar = true;
            }

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.TextLength < 1 || txtSenha.TextLength < 8)
            {
                Bt_Confirmar.Enabled = false;
                Bt_Confirmar.BackColor = Color.GhostWhite;
            }
            else
            {
                Bt_Confirmar.Enabled = true;
                Bt_Confirmar.BackColor = SystemColors.Highlight;
            }
        }
        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.TextLength < 1 || txtSenha.TextLength < 8)
            {
                Bt_Confirmar.Enabled = false;
                Bt_Confirmar.BackColor = Color.GhostWhite;
            }
            else
            {
                Bt_Confirmar.Enabled = true;
                Bt_Confirmar.BackColor = SystemColors.Highlight;
            }
        }

        private void bt_Confirmar_Click(object sender, EventArgs e)
        {
            foreach (var u in usuarios)
            {
                if (u.Email == txtEmail.Text && u.Senha == txtSenha.Text)
                {
                    this.Hide();
                    Form2 f2= new Form2(this);
                    f2.Show();
                }
                else if (txtEmail.Text != u.Email)
                {
                    lbl_EmailInválido.Visible = true;
                    lbl_Email.Focus();
                }
                else if (txtSenha.Text != u.Senha)
                {
                    lbl_SenhaInválida.Visible = true;
                    lbl_Senha.Focus();

                }

            }
        }

            private void labelCadastro_MouseEnter(object sender, EventArgs e)
            {
                labelCadastro.ForeColor = SystemColors.Highlight;
            }

            private void labelEsqueceuSenha_MouseEnter(object sender, EventArgs e)
            {
                labelEsqueceuSenha.ForeColor = SystemColors.Highlight;
            }

            private void labelCadastro_MouseLeave(object sender, EventArgs e)
            {
                labelCadastro.ForeColor = Color.Black;
            }

            private void labelEsqueceuSenha_MouseLeave(object sender, EventArgs e)
            {
                labelEsqueceuSenha.ForeColor = Color.Black;
            }

            private void button1_Click(object sender, EventArgs e)
            {
                this.Hide();
                Form2 f2 = new Form2(this);
                f2.Show();
            }
        }
    }

