using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Security.Policy;
using static C__Challenge.Pagamento;

namespace C__Challenge
{
    public partial class Form2 : Form
    {
        public List<CartaoDeCredito> cartoes;
        public List<Pedido> pedidos = new List<Pedido>();
        public class Pedido
        {
            public string Late {  get; set; }
            public string Americano { get; set; }
            public string Macchiato { get; set; }
            public string Mocha { get; set; }
            public string Espresso { get; set; }
            public string Capuccino { get; set; }
            public string Spaghetti { get; set; }
            public string Lasagna { get; set; }
            public string Penne { get; set; }
            public string fettuccine { get; set; }
            public string Ravioli { get; set; }
            public string Linguini { get; set; }
            public string Tagliatele { get; set; }
            public string Orecchiette { get; set; }
            public string Tiramisu { get; set; }
            public string Canoli { get; set; }
            public string Panna { get; set; }
            public string Zabaglione { get; set; }
            public string Sfogliatella { get; set; }
            public string Torta { get; set; }

        }


        float total = 0f;
        float cafeLatePreço = 8f;
        float cafeAmericanoPreço = 2.50f;
        float cafeMacchiatoPreço = 8f;
        float cafeMochaPreço = 15f;
        float EspressoPreço = 3f;
        float CapuccinoPreço = 5f;

        float SpaghettiPreço = 42f;
        float LasagnaPreço = 139f;
        float PennePreço = 30f;
        float FettuccinePreço = 70f;
        float RavioliPreço = 30f;
        float LinguinePreço = 78f;
        float TagliatellePreço = 43f;
        float OrecchiettePreço = 40f;

        float TiramisuPreço = 33f;
        float CannoliPreço = 85f;
        float PannaPreço = 22f;
        float ZabaglionePreço = 30f;
        float SfogliatellaPreço = 20f;
        float TortaPreço = 105f;


        float totalCaféExpresso = 0;
        float totalCaféAmericano = 0;
        float totalCaféMacchiato = 0;
        float totalCaféMocha = 0;
        float totalEspresso = 0;
        float totalCapuccino = 0;


        float totalSpaghetti = 0;
        float totalLasagna = 0;
        float totalPenne = 0;
        float totalFettuccine = 0;
        float totalRavioli = 0;
        float totalLinguine = 0;
        float totalTagliatelle = 0;
        float totalOrecchiette = 0;

        float totalTiramisu = 0;
        float totalCannoli = 0;
        float totalPanna = 0;
        float totalZabaglione = 0;
        float totalSfogliatella = 0;
        float totalTorta = 0;


        public Login l1;
        public Form2(Login l1)
        {
            InitializeComponent();
            this.l1 = l1;
        }

        public float Total
        {
            get { return total; }
        }

        public void validação()
        {
            if (total > 0)
            {
                bt_FinalizarPedido.Enabled = true;
                bt_FinalizarPedido.BackColor = SystemColors.Highlight;
            }
            else
            {
                bt_FinalizarPedido.Enabled = false;
                bt_FinalizarPedido.BackColor = Color.GhostWhite;
            }
        }


        public void fechar()
        {
            lbl_Descrição.Text = "Clique sobre a imagem de um alimento ou bebida para ver sua descrição";
            bt_FecharImagens.Visible = false;
            pb_Ravioli.Visible = true;
            pb_Tagliatelle.Visible = true;
            pb_Orecchiette.Visible = true;
            pb_Linguini.Visible = true;
            pb_Sfogliatella.Visible = true;
            pb_Torta.Visible = true;

            pb_Americano.Size = new System.Drawing.Size(23, 22);
            pb_Americano.Location = new Point(30, 125);//0, +35

            pb_Latte.Size = new System.Drawing.Size(23, 22);
            pb_Latte.Location = new Point(30, 80);

            pb_Macchiato.Size = new System.Drawing.Size(23, 22);
            pb_Macchiato.Location = new Point(30, 170);

            pb_Mocha.Size = new System.Drawing.Size(23, 22);
            pb_Mocha.Location = new Point(30, 210);

            pb_Espresso.Size = new System.Drawing.Size(23, 22);
            pb_Espresso.Location = new Point(30, 260);

            pb_Capuccino.Size = new System.Drawing.Size(23, 22);
            pb_Capuccino.Location = new Point(30, 305);

            pb_Spaghetti.Size = new System.Drawing.Size(23, 22);
            pb_Spaghetti.Location = new Point(425, 75);

            pb_Lasagna.Size = new System.Drawing.Size(23, 22);
            pb_Lasagna.Location = new Point(425, 112);

            pb_Penne.Size = new System.Drawing.Size(23, 22);
            pb_Penne.Location = new Point(425, 153);

            pb_Fettuccine.Size = new System.Drawing.Size(23, 22);
            pb_Fettuccine.Location = new Point(425, 190);

            pb_Ravioli.Size = new System.Drawing.Size(23, 22);
            pb_Ravioli.Location = new Point(425, 227);

            pb_Linguini.Size = new System.Drawing.Size(23, 22);
            pb_Linguini.Location = new Point(425, 270);

            pb_Tagliatelle.Size = new System.Drawing.Size(23, 22);
            pb_Tagliatelle.Location = new Point(425, 315);

            pb_Orecchiette.Size = new System.Drawing.Size(23, 22);
            pb_Orecchiette.Location = new Point(425, 355);

            pb_Tiramisu.Size = new System.Drawing.Size(23, 22);
            pb_Tiramisu.Location = new Point(980, 75);

            pb_Cannoli.Size = new System.Drawing.Size(23, 22);
            pb_Cannoli.Location = new Point(980, 112);

            pb_Panna.Size = new System.Drawing.Size(23, 22);
            pb_Panna.Location = new Point(980, 153);

            pb_Zabaglione.Size = new System.Drawing.Size(23, 22);
            pb_Zabaglione.Location = new Point(980, 190);

            pb_Sfogliatella.Size = new System.Drawing.Size(23, 22);
            pb_Sfogliatella.Location = new Point(980, 227);

            pb_Torta.Size = new System.Drawing.Size(23, 22);
            pb_Torta.Location = new Point(980, 270);
        }

        private void bt_FinalizarPedido_Click(object sender, EventArgs e)
        {
            List<Pedido> Pedido = new List<Pedido>();
            {
                Pedido p = new Pedido ();
                if( totalCaféExpresso > 0)
                {
                   p.Late = $"[{NUpDown_Late.Value}] Late(s) - R${totalCaféExpresso}";
                }
                if (totalCaféAmericano > 0)
                {
                    p.Americano = $"[{NUpDown_Americano.Value}] Cafe(s) americano(s) - R${totalCaféAmericano}";
                }
                if (totalCaféMacchiato > 0)
                {
                    p.Macchiato= $"[{NUpDown_Macchiato.Value}] Macchiato(s) - R${totalCaféMacchiato}";
                }
                if (totalCaféMocha > 0)
                {
                    p.Mocha = $"[{NUpDown_Mocha.Value}] Mocha(s) - R${totalCaféMocha}";
                }
                if (totalEspresso > 0)
                {
                    p.Espresso = $"[{NUpDown_Espresso.Value}] Espresso(s) - R${totalEspresso}";
                }
                if (totalCapuccino > 0)
                {
                    p.Capuccino = $"[{NUpDown_Capuccino.Value}] capuccino(s) - R${totalCapuccino}";
                }
                if (totalSpaghetti > 0)
                {
                    p.Sfogliatella = $"[{NUpDown_Spaghetti.Value}] Spaghetti(s) - R${totalSpaghetti}";
                }
                if (totalLasagna > 0)
                {
                    p.Lasagna = $"[{NUpDown_Lasagna.Value}] Lasagna(s) - R${totalLasagna}";
                }
                if (totalPenne > 0)
                {
                    p.Penne = $"[{NUpDown_Penne.Value}] Penne(s) - R${totalPenne}";
                }
                if (totalFettuccine > 0)
                {
                    p.fettuccine = $"[{NUpDown_Fettuccine.Value}] Penne(s) - R${totalFettuccine}";
                }
                if (totalRavioli > 0)
                {
                    p.Ravioli = $"[{NUpDown_Ravioli.Value}] Penne(s) - R${totalRavioli}";
                }
                if (totalLinguine > 0)
                {
                    p.Linguini = $"[{NUpDown_Linguine.Value}] Linguine(s) - R${totalLinguine}";
                }
                if (totalTagliatelle > 0)
                {
                    p.Tagliatele = $"[{NUpDown_Tagliatelle.Value}] Tagliatelle(s) - R${totalTagliatelle}";
                }
                if (totalOrecchiette > 0)
                {
                    p.Orecchiette = $"[{NUpDown_Orecchiette.Value}] Orecchiette(s) - R${totalOrecchiette}";
                }
                if (totalTiramisu > 0)
                {
                    p.Tiramisu = $"[{NUpDown_Tiramisu.Value}] Tiramisu(s) - R${totalTiramisu}";
                }
                if (totalCannoli > 0)
                {
                    p.Canoli = $"[{NUpDown_Cannoli.Value}] Cannoli(s) - R${totalCannoli}";
                }
                if (totalPanna > 0)
                {
                    p.Panna = $"[{NUpDown_Panna.Value}] Panna cota(s) - R${totalPanna}";
                }
                if (totalZabaglione > 0)
                {
                    p.Zabaglione = $"[{NUpDown_Zabaglione.Value}] Zabaglione(s) - R${totalZabaglione}";
                }
                if (totalSfogliatella > 0)
                {
                    p.Sfogliatella = $"[{NUpDown_Sfogliatella.Value}] Sfogliatella(s) - R${totalSfogliatella}";
                }
                if (totalTorta > 0)
                {
                    p.Torta = $"[{NUpDown_Torta.Value}] Torta(s) - R${totalTorta}";
                }
                pedidos.Add(p);
            }

            this.Hide();
            MenuPagamento mp = new MenuPagamento(this, cartoes, pedidos);
            mp.Show();
        }

        private void NUpDown_CaféExpresso_ValueChanged(object sender, EventArgs e)
        {

            totalCaféExpresso = 0;



            if (NUpDown_Late.Value == 0)
            {
                bt_Remove_Late.BackColor = Color.GhostWhite;
                bt_Remove_Late.Enabled = false;
            }
            else
            {
                bt_Remove_Late.BackColor = SystemColors.Highlight;
                bt_Remove_Late.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Late.Value; i++)
            {
                totalCaféExpresso += cafeLatePreço;
            }

            lbl_TotalLate.Text = totalCaféExpresso.ToString();

        }

        private void bt_Add_CaféExpresso_Click(object sender, EventArgs e)
        {
            NUpDown_Late.UpButton();
            total += cafeLatePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();

        }

        private void bt_Remove_CaféExpresso_Click(object sender, EventArgs e)
        {
            NUpDown_Late.DownButton();
            total -= cafeLatePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void ScrollBar_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void NUpDown_Americano_ValueChanged(object sender, EventArgs e)
        {
            totalCaféAmericano = 0;

            if (NUpDown_Americano.Value == 0)
            {
                bt_RemoveAmericano.BackColor = Color.GhostWhite;
                bt_RemoveAmericano.Enabled = false;
            }
            else
            {
                bt_RemoveAmericano.BackColor = SystemColors.Highlight;
                bt_RemoveAmericano.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Americano.Value; i++)
            {
                totalCaféAmericano += cafeAmericanoPreço;
            }
            lbl_TotalAmericano.Text = totalCaféAmericano.ToString();

        }

        private void bt_AddAmericano_Click(object sender, EventArgs e)
        {
            NUpDown_Americano.UpButton();
            total += cafeAmericanoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_RemoveAmericano_Click(object sender, EventArgs e)
        {
            NUpDown_Americano.DownButton();
            total -= cafeAmericanoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Macchiato_ValueChanged(object sender, EventArgs e)
        {
            totalCaféMacchiato = 0;



            if (NUpDown_Macchiato.Value == 0)
            {
                bt_Remove_Macchiato.BackColor = Color.GhostWhite;
                bt_Remove_Macchiato.Enabled = false;
            }
            else
            {
                bt_Remove_Macchiato.BackColor = SystemColors.Highlight;
                bt_Remove_Macchiato.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Macchiato.Value; i++)
            {
                totalCaféMacchiato += cafeMacchiatoPreço;
            }

            lbl_TotalMacchiato.Text = totalCaféMacchiato.ToString();

        }

        private void bt_Remove_Macchiato_Click(object sender, EventArgs e)
        {
            NUpDown_Macchiato.DownButton();
            total -= cafeMacchiatoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_Add_Macchiato_Click(object sender, EventArgs e)
        {
            NUpDown_Macchiato.UpButton();
            total += cafeMacchiatoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            fechar();
        }

        private void NUpDown_Mocha_ValueChanged(object sender, EventArgs e)
        {
            totalCaféMocha = 0;



            if (NUpDown_Mocha.Value == 0)
            {
                bt_Remove_Mocha.BackColor = Color.GhostWhite;
                bt_Remove_Mocha.Enabled = false;
            }
            else
            {
                bt_Remove_Mocha.BackColor = SystemColors.Highlight;
                bt_Remove_Mocha.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Mocha.Value; i++)
            {
                totalCaféMocha += cafeMochaPreço;
            }

            lbl_TotalMocha.Text = totalCaféMocha.ToString();
        }

        private void bt_Add_Mocha_Click(object sender, EventArgs e)
        {
            NUpDown_Mocha.UpButton();
            total += cafeMochaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_Remove_Mocha_Click(object sender, EventArgs e)
        {
            NUpDown_Mocha.DownButton();
            total -= cafeMochaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_Sair_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Deseja fechar o site?", "Sair?",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                this.Close();
                l1.Show();
            }
        }

        private void NUpDown_Spaghetti_ValueChanged(object sender, EventArgs e)
        {
            totalSpaghetti = 0;



            if (NUpDown_Spaghetti.Value == 0)
            {
                bt_RemoveSpaghetti.BackColor = Color.GhostWhite;
                bt_RemoveSpaghetti.Enabled = false;
            }
            else
            {
                bt_RemoveSpaghetti.BackColor = SystemColors.Highlight;
                bt_RemoveSpaghetti.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Spaghetti.Value; i++)
            {
                totalSpaghetti += SpaghettiPreço;
            }

            lbl_TotalSpaghetti.Text = totalSpaghetti.ToString();
        }

        private void bt_RemoveSpaghetti_Click(object sender, EventArgs e)
        {
            NUpDown_Spaghetti.DownButton();
            total -= SpaghettiPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddSpaghetti_Click(object sender, EventArgs e)
        {
            NUpDown_Spaghetti.UpButton();
            total += SpaghettiPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Lasagna_ValueChanged(object sender, EventArgs e)
        {
            totalLasagna = 0;



            if (NUpDown_Lasagna.Value == 0)
            {
                bt_RemoveLasagna.BackColor = Color.GhostWhite;
                bt_RemoveLasagna.Enabled = false;
            }
            else
            {
                bt_RemoveLasagna.BackColor = SystemColors.Highlight;
                bt_RemoveLasagna.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Lasagna.Value; i++)
            {
                totalLasagna += LasagnaPreço;
            }

            lbl_TotalLasagna.Text = totalLasagna.ToString();
        }

        private void bt_RemoveLasagna_Click(object sender, EventArgs e)
        {
            NUpDown_Lasagna.DownButton();
            total -= LasagnaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddLasagna_Click(object sender, EventArgs e)
        {
            NUpDown_Lasagna.UpButton();
            total += LasagnaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Penne_ValueChanged(object sender, EventArgs e)
        {
            totalPenne = 0;



            if (NUpDown_Penne.Value == 0)
            {
                bt_RemovePenne.BackColor = Color.GhostWhite;
                bt_RemovePenne.Enabled = false;
            }
            else
            {
                bt_RemovePenne.BackColor = SystemColors.Highlight;
                bt_RemovePenne.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Penne.Value; i++)
            {
                totalPenne += PennePreço;
            }

            lbl_TotalPenne.Text = totalPenne.ToString();
        }

        private void bt_RemovePenne_Click(object sender, EventArgs e)
        {
            NUpDown_Penne.DownButton();
            total -= PennePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_Penne_Click(object sender, EventArgs e)
        {
            NUpDown_Penne.UpButton();
            total += PennePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Fettuccine_ValueChanged(object sender, EventArgs e)
        {
            totalFettuccine = 0;



            if (NUpDown_Fettuccine.Value == 0)
            {
                bt_RemoveFettuccine.BackColor = Color.GhostWhite;
                bt_RemoveFettuccine.Enabled = false;
            }
            else
            {
                bt_RemoveFettuccine.BackColor = SystemColors.Highlight;
                bt_RemoveFettuccine.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Fettuccine.Value; i++)
            {
                totalFettuccine += FettuccinePreço;
            }

            lbl_TotalFettuccine.Text = totalFettuccine.ToString();
        }

        private void bt_RemoveFettuccine_Click(object sender, EventArgs e)
        {
            NUpDown_Fettuccine.DownButton();
            total -= FettuccinePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddFettuccine_Click(object sender, EventArgs e)
        {
            NUpDown_Fettuccine.UpButton();
            total += FettuccinePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Ravioli_ValueChanged(object sender, EventArgs e)
        {
            totalRavioli = 0;



            if (NUpDown_Ravioli.Value == 0)
            {
                bt_RemoveRavioli.BackColor = Color.GhostWhite;
                bt_RemoveRavioli.Enabled = false;
            }
            else
            {
                bt_RemoveRavioli.BackColor = SystemColors.Highlight;
                bt_RemoveRavioli.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Ravioli.Value; i++)
            {
                totalRavioli += RavioliPreço;
            }

            lbl_TotalRavioli.Text = totalRavioli.ToString();
        }

        private void bt_RemoveRavioli_Click(object sender, EventArgs e)
        {
            NUpDown_Ravioli.DownButton();
            total -= RavioliPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddRavioli_Click(object sender, EventArgs e)
        {
            NUpDown_Ravioli.UpButton();
            total += RavioliPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Linguine_ValueChanged(object sender, EventArgs e)
        {
            totalLinguine = 0;


            if (NUpDown_Linguine.Value == 0)
            {
                bt_RemoveLinguine.BackColor = Color.GhostWhite;
                bt_RemoveLinguine.Enabled = false;
            }
            else
            {
                bt_RemoveLinguine.BackColor = SystemColors.Highlight;
                bt_RemoveLinguine.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Linguine.Value; i++)
            {
                totalLinguine += LinguinePreço;
            }

            lbl_TotalLinguine.Text = totalLinguine.ToString();
        }

        private void bt_RemoveLinguine_Click(object sender, EventArgs e)
        {
            NUpDown_Linguine.DownButton();
            total -= LinguinePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddLinguine_Click(object sender, EventArgs e)
        {
            NUpDown_Linguine.UpButton();
            total += LinguinePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Tagliatelle_ValueChanged(object sender, EventArgs e)
        {
            totalTagliatelle = 0;


            if (NUpDown_Tagliatelle.Value == 0)
            {
                bt_RemoveTagliatelle.BackColor = Color.GhostWhite;
                bt_RemoveTagliatelle.Enabled = false;
            }
            else
            {
                bt_RemoveTagliatelle.BackColor = SystemColors.Highlight;
                bt_RemoveTagliatelle.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Tagliatelle.Value; i++)
            {
                totalTagliatelle += TagliatellePreço;
            }

            lbl_TotalTagliatelle.Text = totalTagliatelle.ToString();
        }

        private void bt_RemoveTagliatelle_Click(object sender, EventArgs e)
        {
            NUpDown_Tagliatelle.DownButton();
            total -= TagliatellePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddTagliatelle_Click(object sender, EventArgs e)
        {
            NUpDown_Tagliatelle.UpButton();
            total += TagliatellePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Orecchiette_ValueChanged(object sender, EventArgs e)
        {
            totalOrecchiette = 0;


            if (NUpDown_Orecchiette.Value == 0)
            {
                bt_RemoveOrecchiette.BackColor = Color.GhostWhite;
                bt_RemoveOrecchiette.Enabled = false;
            }
            else
            {
                bt_RemoveOrecchiette.BackColor = SystemColors.Highlight;
                bt_RemoveOrecchiette.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Orecchiette.Value; i++)
            {
                totalOrecchiette += OrecchiettePreço;
            }

            lbl_TotalOrecchiette.Text = totalOrecchiette.ToString();
        }

        private void bt_RemoveOrecchiette_Click(object sender, EventArgs e)
        {
            NUpDown_Orecchiette.DownButton();
            total -= OrecchiettePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddOrecchiette_Click(object sender, EventArgs e)
        {
            NUpDown_Orecchiette.UpButton();
            total += OrecchiettePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Espresso_ValueChanged(object sender, EventArgs e)
        {
            totalEspresso = 0;


            if (NUpDown_Espresso.Value == 0)
            {
                bt_RemoveEspresso.BackColor = Color.GhostWhite;
                bt_RemoveEspresso.Enabled = false;
            }
            else
            {
                bt_RemoveEspresso.BackColor = SystemColors.Highlight;
                bt_RemoveEspresso.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Espresso.Value; i++)
            {
                totalEspresso += EspressoPreço;
            }

            lbl_TotalEspresso.Text = totalEspresso.ToString();
        }

        private void bt_RemoveEspresso_Click(object sender, EventArgs e)
        {
            NUpDown_Espresso.DownButton();
            total -= EspressoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddEspresso_Click(object sender, EventArgs e)
        {
            NUpDown_Espresso.UpButton();
            total += EspressoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Capuccino_ValueChanged(object sender, EventArgs e)
        {
            totalCapuccino = 0;


            if (NUpDown_Capuccino.Value == 0)
            {
                bt_RemoveCapuccino.BackColor = Color.GhostWhite;
                bt_RemoveCapuccino.Enabled = false;
            }
            else
            {
                bt_RemoveCapuccino.BackColor = SystemColors.Highlight;
                bt_RemoveCapuccino.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Capuccino.Value; i++)
            {
                totalCapuccino += CapuccinoPreço;
            }

            lbl_TotalCapuccino.Text = totalCapuccino.ToString();
        }

        private void bt_RemoveCapuccino_Click(object sender, EventArgs e)
        {
            NUpDown_Capuccino.DownButton();
            total -= CapuccinoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddCapucinno_Click(object sender, EventArgs e)
        {
            NUpDown_Capuccino.UpButton();
            total += CapuccinoPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Tiramisu_ValueChanged(object sender, EventArgs e)
        {
            totalTiramisu = 0;


            if (NUpDown_Tiramisu.Value == 0)
            {
                bt_RemoveTiramisu.BackColor = Color.GhostWhite;
                bt_RemoveTiramisu.Enabled = false;
            }
            else
            {
                bt_RemoveTiramisu.BackColor = SystemColors.Highlight;
                bt_RemoveTiramisu.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Tiramisu.Value; i++)
            {
                totalTiramisu += TiramisuPreço;
            }

            lbl_TotalTiramisu.Text = totalTiramisu.ToString();
        }

        private void bt_RemoveTiramisu_Click(object sender, EventArgs e)
        {
            NUpDown_Tiramisu.DownButton();
            total -= TiramisuPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddTiramisu_Click(object sender, EventArgs e)
        {
            NUpDown_Tiramisu.UpButton();
            total += TiramisuPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown2_Cannoli_ValueChanged(object sender, EventArgs e)
        {
            totalCannoli = 0;


            if (NUpDown_Cannoli.Value == 0)
            {
                bt_RemoveCannoli.BackColor = Color.GhostWhite;
                bt_RemoveCannoli.Enabled = false;
            }
            else
            {
                bt_RemoveCannoli.BackColor = SystemColors.Highlight;
                bt_RemoveCannoli.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Cannoli.Value; i++)
            {
                totalCannoli += CannoliPreço;
            }

            lbl_TotalCannoli.Text = totalCannoli.ToString();
        }

        private void bt_RemoveCannoli_Click(object sender, EventArgs e)
        {
            NUpDown_Cannoli.DownButton();
            total -= CannoliPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddCannoli_Click(object sender, EventArgs e)
        {
            NUpDown_Cannoli.UpButton();
            total += CannoliPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Panna_ValueChanged(object sender, EventArgs e)
        {
            totalPanna = 0;


            if (NUpDown_Panna.Value == 0)
            {
                bt_RemovePanna.BackColor = Color.GhostWhite;
                bt_RemovePanna.Enabled = false;
            }
            else
            {
                bt_RemovePanna.BackColor = SystemColors.Highlight;
                bt_RemovePanna.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Panna.Value; i++)
            {
                totalPanna += PannaPreço;
            }

            lbl_TotalPanna.Text = totalPanna.ToString();
        }

        private void bt_RemovePanna_Click(object sender, EventArgs e)
        {
            NUpDown_Panna.DownButton();
            total -= PannaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddPanna_Click(object sender, EventArgs e)
        {
            NUpDown_Panna.UpButton();
            total += PannaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Zabaglione_ValueChanged(object sender, EventArgs e)
        {
            totalZabaglione = 0;


            if (NUpDown_Zabaglione.Value == 0)
            {
                bt_RemoveZabaglione.BackColor = Color.GhostWhite;
                bt_RemoveZabaglione.Enabled = false;
            }
            else
            {
                bt_RemoveZabaglione.BackColor = SystemColors.Highlight;
                bt_RemoveZabaglione.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Zabaglione.Value; i++)
            {
                totalZabaglione += ZabaglionePreço;
            }

            lbl_TotalZabaglione.Text = totalZabaglione.ToString();
        }

        private void bt_RemoveZabaglione_Click(object sender, EventArgs e)
        {
            NUpDown_Zabaglione.DownButton();
            total -= ZabaglionePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddZabaglione_Click(object sender, EventArgs e)
        {
            NUpDown_Zabaglione.UpButton();
            total += ZabaglionePreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Sfogliatella_ValueChanged(object sender, EventArgs e)
        {
            totalSfogliatella = 0;


            if (NUpDown_Sfogliatella.Value == 0)
            {
                bt_RemoveSfogliatella.BackColor = Color.GhostWhite;
                bt_RemoveSfogliatella.Enabled = false;
            }
            else
            {
                bt_RemoveSfogliatella.BackColor = SystemColors.Highlight;
                bt_RemoveSfogliatella.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Sfogliatella.Value; i++)
            {
                totalSfogliatella += SfogliatellaPreço;
            }

            lbl_TotalSfogliatella.Text = totalSfogliatella.ToString();
        }

        private void bt_RemoveSfogliatella_Click(object sender, EventArgs e)
        {
            NUpDown_Sfogliatella.DownButton();
            total -= SfogliatellaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddSfogliatella_Click(object sender, EventArgs e)
        {
            NUpDown_Sfogliatella.UpButton();
            total += SfogliatellaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void NUpDown_Torta_ValueChanged(object sender, EventArgs e)
        {
            totalTorta = 0;


            if (NUpDown_Torta.Value == 0)
            {
                bt_RemoveTorta.BackColor = Color.GhostWhite;
                bt_RemoveTorta.Enabled = false;
            }
            else
            {
                bt_RemoveTorta.BackColor = SystemColors.Highlight;
                bt_RemoveTorta.Enabled = true;
            }

            for (int i = 0; i < NUpDown_Torta.Value; i++)
            {
                totalTorta += TortaPreço;
            }

            lbl_TotalTorta.Text = totalTorta.ToString();
        }

        private void bt_RemoveTorta_Click(object sender, EventArgs e)
        {
            NUpDown_Torta.DownButton();
            total -= TortaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }

        private void bt_AddTorta_Click(object sender, EventArgs e)
        {
            NUpDown_Torta.UpButton();
            total += TortaPreço;
            lbl_TotalPreço.Text = total.ToString();
            validação();
        }




       

        private void bt_FecharImagens_Click(object sender, EventArgs e)
        {
            fechar();
        }

        private void pb_Americano_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Americano.Size = new System.Drawing.Size(800, 400);
            pb_Americano.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Espresso diluído com água quente, resultando em um café mais suave e menos concentrado. " +
                "A proporção tradicional é de 1/3 de espresso para 2/3 de água.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes " +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }


        private void pb_Latte_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Latte.Size = new System.Drawing.Size(800, 400);
            pb_Latte.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Café espresso misturado com uma grande quantidade de leite vaporizado" +
                " e uma fina camada de espuma de leite. Geralmente servido em um copo grande e pode ser" +
                " aromatizado com xaropes de baunilha, caramelo, entre outros. \n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes " +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Macchiato_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Macchiato.Size = new System.Drawing.Size(800, 400);
            pb_Macchiato.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Espresso manchado com uma pequena quantidade de espuma de leite, " +
                "resultando em um sabor forte com apenas um toque de leite. \n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes " +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Mocha_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Mocha.Size = new System.Drawing.Size(800, 400);
            pb_Mocha.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Variedade de café latte com adição de chocolate, misturando espresso, " +
                "leite vaporizado e calda de chocolate coberto com chantilly.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes " +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Espresso_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Espresso.Size = new System.Drawing.Size(800, 400);
            pb_Espresso.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Café forte e concentrado, preparado forçando uma pequena quantidade " +
                "de água quente através de grãos de café finamente moídos. " +
                "É a base para muitas outras bebidas de café.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes " +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Capuccino_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Capuccino.Size = new System.Drawing.Size(800, 400);
            pb_Capuccino.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Café espresso coberto com uma quantidade igual de leite vaporizado " +
                "e uma camada de espuma de leite por cima, frequentemente polvilhado " +
                "com cacau ou canela.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Spaghetti_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Spaghetti.Size = new System.Drawing.Size(800, 400);
            pb_Spaghetti.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Spaghetti cozido al dente servido com um molho cremoso à base de ovos, " +
                "queijo Pecorino Romano, guanciale (bochecha de porco curada) e pimenta-do-reino.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Lasagna_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Lasagna.Size = new System.Drawing.Size(800, 400);
            pb_Lasagna.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Camadas de massa intercaladas com molho à bolonhesa (carne moída" +
                " cozida com tomates e temperos), molho bechamel (molho branco) e queijo " +
                "Parmigiano-Reggiano, assadas no forno até dourar.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }
        private void pb_Penne_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Penne.Size = new System.Drawing.Size(800, 400);
            pb_Penne.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Penne servido com um molho picante de tomate, alho, azeite de oliva " +
                "e pimenta vermelha, finalizado com uma pitada de salsa fresca.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Fettuccine_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Fettuccine.Size = new System.Drawing.Size(800, 400);
            pb_Fettuccine.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Fettuccine cozido al dente misturado com um molho rico e cremoso " +
                "feito de manteiga, creme de leite e queijo Parmigiano-Reggiano.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Ravioli_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Ravioli.Size = new System.Drawing.Size(800, 400);
            pb_Ravioli.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Raviolis recheados com uma mistura de ricota e espinafre," +
                " servidos com molho de manteiga e sálvia ou um leve molho de tomate.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Linguini_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Size = new System.Drawing.Size(800, 400);
            pb_Linguini.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Linguine acompanhado de amêijoas frescas cozidas com alho, " +
                "azeite de oliva, vinho branco e um toque de pimenta vermelha, " +
                "finalizado com salsa picada.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Tagliatelle_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Ravioli.Visible = false;
            pb_Linguini.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Tagliatelle.Size = new System.Drawing.Size(800, 400);
            pb_Tagliatelle.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Tagliatelle cozido al dente servido com um rico molho ragù à bolonhesa," +
                " feito com carne moída, tomate, cenoura, cebola, vinho tinto e temperos.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Orecchiette_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Linguini.Visible = false;
            pb_Orecchiette.Size = new System.Drawing.Size(800, 400);
            pb_Orecchiette.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Orecchiette (massa em forma de 'orelhinhas') servida com brócolis-rabe" +
                " (cime di rapa), alho, anchovas, pimenta vermelha e azeite de oliva.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Tiramisu_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Tiramisu.Size = new System.Drawing.Size(800, 400);
            pb_Tiramisu.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Sobremesa clássica italiana feita com camadas de biscoitos savoiardi " +
                "embebidos em café, intercaladas com um creme de mascarpone, ovos e açúcar," +
                " polvilhada com cacau em pó.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Cannoli_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Cannoli.Size = new System.Drawing.Size(800, 400);
            pb_Cannoli.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Tubos de massa frita recheados com um creme doce de ricota e açúcar, " +
                "frequentemente decorados com frutas cristalizadas, pedaços de chocolate ou pistache.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Panna_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Panna.Size = new System.Drawing.Size(800, 400);
            pb_Panna.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Sobremesa cremosa e gelatinosa feita de creme de leite, açúcar e " +
                "baunilha, geralmente servida com calda de frutas vermelhas ou caramelo.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_zabaglione_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Visible = false;
            pb_Zabaglione.Size = new System.Drawing.Size(800, 400);
            pb_Zabaglione.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Creme leve e espumoso feito com gemas de ovo, açúcar e vinho Marsala," +
                " tradicionalmente servido com frutas frescas ou biscoitos.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Sfogliatella_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Torta.Visible = false;
            pb_Sfogliatella.Size = new System.Drawing.Size(800, 400);
            pb_Sfogliatella.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Massa folhada em forma de concha, recheada com um creme de ricota, " +
                "semolina e frutas cristalizadas, originária da região da Campânia.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void pb_Torta_Click(object sender, EventArgs e)
        {
            fechar();
            pb_Ravioli.Visible = false;
            pb_Tagliatelle.Visible = false;
            pb_Orecchiette.Visible = false;
            pb_Linguini.Visible = false;
            pb_Sfogliatella.Visible = false;
            pb_Torta.Size = new System.Drawing.Size(800, 400);
            pb_Torta.Location = new System.Drawing.Point(400, 236);
            bt_FecharImagens.Visible = true;
            lbl_Descrição.Text = "Torta recheada com creme de confeiteiro aromatizado com limão, " +
                "coberta com pinhões e açúcar de confeiteiro, típica da Toscana.\n\n" +
                "Obs: Todas as imagens são ilustrativas e os produtos são embalados de formas diferentes" +
                "no delivery";
            lbl_Descrição.AccessibleDescription = lbl_Descrição.Text;
        }

        private void Form2_MouseClick(object sender, MouseEventArgs e)
        {
            fechar();
        }


        private void bt_LimparPedido_Click(object sender, EventArgs e)
        {
            total = 0;
            lbl_TotalPreço.Text = total.ToString();
            bt_FinalizarPedido.Enabled = false;
            bt_FinalizarPedido.BackColor = Color.GhostWhite;
            NUpDown_Americano.Value = 0;
            NUpDown_Late.Value = 0;
            NUpDown_Macchiato.Value = 0;
            NUpDown_Mocha.Value = 0;
            NUpDown_Espresso.Value = 0;
            NUpDown_Capuccino.Value = 0;

            NUpDown_Spaghetti.Value = 0;
            NUpDown_Lasagna.Value = 0;
            NUpDown_Penne.Value = 0;
            NUpDown_Fettuccine.Value = 0;
            NUpDown_Ravioli.Value = 0;
            NUpDown_Linguine.Value = 0;
            NUpDown_Tagliatelle.Value = 0;
            NUpDown_Orecchiette.Value = 0;

            NUpDown_Tiramisu.Value = 0;
            NUpDown_Cannoli.Value= 0;
            NUpDown_Panna.Value = 0;
            NUpDown_Zabaglione.Value = 0;
            NUpDown_Sfogliatella.Value = 0;
            NUpDown_Torta.Value = 0;
        }
    }

}
