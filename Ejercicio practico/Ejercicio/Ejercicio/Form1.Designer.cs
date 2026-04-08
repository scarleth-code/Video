namespace Ejercicio
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            txtnombre = new TextBox();
            lblseguro = new Label();
            rbBasico = new RadioButton();
            rbTeerceros = new RadioButton();
            rbtotal = new RadioButton();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            chkAudio = new CheckBox();
            chkAire = new CheckBox();
            lblEquipo = new Label();
            lblCosto = new Label();
            txtCoato = new TextBox();
            btCotizar = new Button();
            txtCotizacion = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(135, 21);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(205, 14);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(173, 27);
            txtnombre.TabIndex = 1;
            // 
            // lblseguro
            // 
            lblseguro.AutoSize = true;
            lblseguro.Location = new Point(4, 26);
            lblseguro.Name = "lblseguro";
            lblseguro.Size = new Size(56, 20);
            lblseguro.TabIndex = 2;
            lblseguro.Text = "Seguro";
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Checked = true;
            rbBasico.Location = new Point(129, 26);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(73, 24);
            rbBasico.TabIndex = 3;
            rbBasico.TabStop = true;
            rbBasico.Text = "Basico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // rbTeerceros
            // 
            rbTeerceros.AutoSize = true;
            rbTeerceros.Location = new Point(129, 56);
            rbTeerceros.Name = "rbTeerceros";
            rbTeerceros.Size = new Size(99, 24);
            rbTeerceros.TabIndex = 4;
            rbTeerceros.TabStop = true;
            rbTeerceros.Text = "A Terceros";
            rbTeerceros.UseVisualStyleBackColor = true;
            // 
            // rbtotal
            // 
            rbtotal.AutoSize = true;
            rbtotal.Location = new Point(129, 86);
            rbtotal.Name = "rbtotal";
            rbtotal.Size = new Size(63, 24);
            rbtotal.TabIndex = 5;
            rbtotal.Text = "Total";
            rbtotal.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbBasico);
            groupBox1.Controls.Add(rbtotal);
            groupBox1.Controls.Add(lblseguro);
            groupBox1.Controls.Add(rbTeerceros);
            groupBox1.Location = new Point(90, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(255, 123);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seguros a seleccionar";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkAudio);
            groupBox2.Controls.Add(chkAire);
            groupBox2.Controls.Add(lblEquipo);
            groupBox2.Location = new Point(375, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(243, 123);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Equipamiento";
            // 
            // chkAudio
            // 
            chkAudio.AutoSize = true;
            chkAudio.Location = new Point(79, 63);
            chkAudio.Name = "chkAudio";
            chkAudio.Size = new Size(127, 24);
            chkAudio.TabIndex = 2;
            chkAudio.Text = "Sistema Audio";
            chkAudio.UseVisualStyleBackColor = true;
            // 
            // chkAire
            // 
            chkAire.AutoSize = true;
            chkAire.Location = new Point(79, 33);
            chkAire.Name = "chkAire";
            chkAire.Size = new Size(161, 24);
            chkAire.TabIndex = 1;
            chkAire.Text = "Aire acondicionado";
            chkAire.UseVisualStyleBackColor = true;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Location = new Point(17, 33);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(56, 20);
            lblEquipo.TabIndex = 0;
            lblEquipo.Text = "Equipo";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(73, 211);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(47, 20);
            lblCosto.TabIndex = 8;
            lblCosto.Text = "Costo";
            // 
            // txtCoato
            // 
            txtCoato.Location = new Point(126, 204);
            txtCoato.Name = "txtCoato";
            txtCoato.Size = new Size(173, 27);
            txtCoato.TabIndex = 9;
            txtCoato.TextAlign = HorizontalAlignment.Right;
            // 
            // btCotizar
            // 
            btCotizar.Location = new Point(375, 197);
            btCotizar.Name = "btCotizar";
            btCotizar.Size = new Size(167, 48);
            btCotizar.TabIndex = 10;
            btCotizar.Text = "Cotizar";
            btCotizar.UseVisualStyleBackColor = true;
            btCotizar.Click += btCotizar_Click;
            // 
            // txtCotizacion
            // 
            txtCotizacion.Location = new Point(39, 251);
            txtCotizacion.Multiline = true;
            txtCotizacion.Name = "txtCotizacion";
            txtCotizacion.Size = new Size(688, 195);
            txtCotizacion.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(txtCotizacion);
            Controls.Add(btCotizar);
            Controls.Add(txtCoato);
            Controls.Add(lblCosto);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtnombre);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtnombre;
        private Label lblseguro;
        private RadioButton rbBasico;
        private RadioButton rbTeerceros;
        private RadioButton rbtotal;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private CheckBox chkAire;
        private Label lblEquipo;
        private CheckBox chkAudio;
        private Label lblCosto;
        private TextBox txtCoato;
        private Button btCotizar;
        private TextBox txtCotizacion;
    }
}
