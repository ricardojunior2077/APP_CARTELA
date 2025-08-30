using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_CARTELA
{
    internal class Cartela
    {
        public List<Label> Nums { get; set; }

        public Cartela(int Qtd) {
            Nums = new List<Label>();
            int i = 0;
            while (i < Qtd) {
                Label n = new Label() {
                Text = (i + 1).ToString().PadLeft(2, '0'),                
                AutoSize = false,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                };
                Nums.Add(n);
                i++;
            }
        }

    }
}
