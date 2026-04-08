namespace Ejercicio
{
    partial class PictureBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Picimagen = new System.Windows.Forms.PictureBox();
            btCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)Picimagen).BeginInit();
            SuspendLayout();
            // 
            // Picimagen
            // 
            Picimagen.Image = Properties.Resources.R;
            Picimagen.Location = new Point(83, 52);
            Picimagen.Name = "Picimagen";
            Picimagen.Size = new Size(369, 271);
            Picimagen.SizeMode = PictureBoxSizeMode.Zoom;
            Picimagen.TabIndex = 0;
            Picimagen.TabStop = false;
            // 
            // btCargar
            // 
            btCargar.Location = new Point(524, 106);
            btCargar.Name = "btCargar";
            btCargar.Size = new Size(165, 54);
            btCargar.TabIndex = 1;
            btCargar.Text = "Cargar";
            btCargar.UseVisualStyleBackColor = true;
            btCargar.Click += btCargar_Click;
            // 
            // PictureBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btCargar);
            Controls.Add(Picimagen);
            Name = "PictureBox";
            Text = "PictureBox";
            ((System.ComponentModel.ISupportInitialize)Picimagen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox Picimagen;
        private Button btCargar;
    }
}