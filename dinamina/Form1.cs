using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dinamina
{
    public partial class Dinamica : Form
    {
        int valor = 1;
        Point ponto = new Point(10, 10);
        public Dinamica()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Label novo = new Label();
            novo.Text = valor++.ToString();
            novo.Location = ponto;
            novo.Size = new Size(30, 20);
            novo.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(novo);

            //CONTROLAR A POSIÇÃO DOS NOVOS LABELS

            ponto.Y += 30;
            if (ponto.Y + 20 > this.ClientSize.Height)
            {
                ponto.Y = 10;
                ponto.X += 50;
            }

        }
    }
}
