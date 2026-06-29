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
    public partial class ConfirmarEmail : Form
    {
        public Login l1;
        public List<Cadastro2.Usuario> usuarios { get; set; }
        public ConfirmarEmail(Login l1, List<Cadastro2.Usuario> usuarios)
        {
            InitializeComponent();
            this.l1 = l1;
            this.usuarios = usuarios ?? new List<Cadastro2.Usuario>();
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.GhostWhite;
        }


        private void txtEmail_Leave(object sender, EventArgs e)
        {
            txtEmail.BackColor = Color.White;
        }


        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
             if (usuarios.Count > 0)
             {
                 if (txtEmail.Text == usuarios[0].Email)
                 bt_Confirmar.BackColor = SystemColors.Highlight;
                 bt_Confirmar.Enabled = true;
             }
             else
             {
                 bt_Confirmar.BackColor = Color.GhostWhite;
                 bt_Confirmar.Enabled = false;
             }

        }


        private void bt_Confirmar_Click(object sender, EventArgs e)
        {
            this.Hide();
            RedefinirSenha rs = new RedefinirSenha(this, usuarios); 
            rs.Show();
        }

        private void bt_Voltar_Click(object sender, EventArgs e)
        {
            this.Hide();
            l1.Show();
        }

        private void ConfirmarEmail_Load(object sender, EventArgs e)
        {
           
        }
    }
}
