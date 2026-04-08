namespace Ejercicio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCotizar_Click(object sender, EventArgs e)
        {
            double costo = 0.0;
            string cotizacion = "";

            cotizacion = "Cotizacion de auto para " + txtnombre.Text + "\r\n";

            // Obtener costo inicial
            costo = Convert.ToDouble(txtCoato.Text);

            //Verificar seguros

            if (rbBasico.Checked == true)
            {
                costo = costo + 500.0;
                cotizacion += " Lleva seguro basico de 500L. \r\n";

            }

            if (rbTeerceros.Checked == true)
            {
                costo += 700.0;
                cotizacion += " Lleva seguro a terceros de 700L. \r\n";

            }

            if (rbtotal.Checked == true)
            {
                costo += 1000.0;
                cotizacion += " Lleva un seguro total de 1000L. \r\n";

            }

            //Verificar Equipo

            if (chkAire.Checked == true)
            {
                costo += 500.0;
                cotizacion += "Con Aire acondicionado de 500L. \r\n";
            }

            if (chkAudio.Checked == true)
            {
                costo += 700.0;
                cotizacion += "Con sistema de Audio de 700L. \r\n";
            }

            //Mostramos total

            cotizacion += "El total a pagar es de " + costo.ToString();

            txtCotizacion.Text = cotizacion;
        }
    }
}
