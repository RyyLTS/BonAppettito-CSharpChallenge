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
    public partial class Início : Form
    {
        public Início()
        {
            InitializeComponent();
        }
        public List<Usuario> usuarios = new List<Usuario>();
        private void Bt_Confirmar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l1 = new Login(usuarios);
            l1.Show();
        }

        private void Início_Load(object sender, EventArgs e)
        {

        }
    }
}
