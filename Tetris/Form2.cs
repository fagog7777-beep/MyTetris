using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Tetris
{
    public partial class TetrisMenu : Form
    {
        public TetrisMenu()
        {
            InitializeComponent();
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (Game secondForm = new Game(1000))
            {
                secondForm.ShowDialog();
            }
            this.Show();
        }

        private void btnNormal_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (Game secondForm = new Game(500))
            {
                secondForm.ShowDialog();
            }
            this.Show();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (Game secondForm = new Game(150))
            {
                secondForm.ShowDialog();
            }
            this.Show();
        }
    }
}
