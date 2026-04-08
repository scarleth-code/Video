using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Ejercicio
{
    public partial class PictureBox : Form
    {
        public PictureBox()
        {
            InitializeComponent();
        }

        private void btCargar_Click(object sender, EventArgs e)
        {
            Image miImagen = Image.FromFile("Camisa.PNG");

            Picimagen.Image = miImagen;
            Picimagen.SizeMode = PictureBoxSizeMode.Zoom;

        }
    }
}
