using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj15 : Form
    {
        public FormEj15()
        {
            this.Text = "Ejercicio 15: Suma y producto de pares (20 a 30)";
            this.Size = new Size(600, 470);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 15: Suma y producto de pares (20 a 30)";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Calcular y visualizar la suma y el producto de los números pares comprendidos entre 20 y 30, ambos inclusive.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);


            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 165);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 210);
            txtResultado.Size = new Size(540, 160);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 380);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();

                int suma = 0;
                long producto = 1;
                for (int x = 20; x <= 30; x += 2)
                {
                    suma += x;
                    producto *= x;
                }
                sb.AppendLine("Rango: números pares del 20 al 30");
                sb.AppendLine($"La suma es: {suma}");
                sb.AppendLine($"El producto es: {producto}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}