using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace APP_CARTELA
{
    public class Cartela
    {
        public List<Label> Nums { get; set; }

        public Cartela(int Qtd)
        {
            Nums = new List<Label>();
            int i = 0;
            while (i < Qtd)
            {
                Label n = new Label()
                {
                    Text = (i + 1).ToString().PadLeft(2, '0'),
                    ForeColor = Color.Green,
                    AutoSize = false,
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Image = Image.FromFile("bola.png"),
                    Font = new Font("Agent Red", 14)
                };
                if (i == 99) n.Text = "100";
                Nums.Add(n);
                i++;
            }
        }
        public void Desenhar(Panel p, int lin, int col)
        {
            int pv = 0;
            int ph = 0;
            p.Controls.Clear(); // limpar painel 
            int i = 0;
            foreach (Label n in Nums)
            {
                n.Width = p.Width / col;
                n.Height = p.Height / lin;
                if (i % col == 0 && i != 0)
                {
                    ph = 0;
                    pv += n.Height;
                }
                n.Left = ph;
                n.Top = pv;
                ph += n.Width;
                p.Controls.Add(n);
                i++;

            }
        }
        public void Sortear(int qtd)
        {
            List<int> sorteio = new List<int>();
            int i = 0;
            while (i < qtd)
            {
                Random bola = new Random();
                int num = bola.Next(0, Nums.Count());
                if (sorteio.Contains(num)) i--;
                else sorteio.Add(num);
                i++;
            }
            foreach (int n in sorteio)
            {
                Nums[n].ForeColor = Color.Red;
                Nums[n].Image = Image.FromFile("bola_sorteada.png");
            }
        }
    }
}