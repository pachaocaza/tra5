using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tra5
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void CarrerasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();  // Formulario de carreras
            frm.Show();
            this.Hide();
        }

        private void ParticipantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormParticipantes frm = new FormParticipantes(); // Formulario de participantes
            frm.Show();
            this.Hide();
        }

        private void ResultadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            // Quitar dock
            menuStrip1.Dock = DockStyle.None;

            // Fuente más grande
            menuStrip1.Font = new Font("Segoe UI", 24, FontStyle.Bold);

            // Padding para más altura
            menuStrip1.Padding = new Padding(20, 20, 20, 20);

            // Hacer cada botón más ancho
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.AutoSize = false;
                item.Width = 160;
                item.TextAlign = ContentAlignment.MiddleCenter;
            }

            // Centrado inicial
            menuStrip1.Left = (this.ClientSize.Width - menuStrip1.Width) / 2;
            menuStrip1.Top = 20;
        }

        private void SalirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
