using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj06 : Form
    {
        public FormEj06()
        {
            this.Text = "Ejercicio 6: Suma de los N primeros números naturales";
            this.Size = new Size(600, 505);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 6: Suma de los N primeros números naturales";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Calcular mediante un algoritmo repetitivo la suma de los N primeros números naturales.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_numero = new Label();
            lbl_numero.Text = "Número N:";
            lbl_numero.Location = new Point(30, 154);
            lbl_numero.AutoSize = true;
            this.Controls.Add(lbl_numero);

            TextBox txt_numero = new TextBox();
            txt_numero.Location = new Point(230, 150);
            txt_numero.Size = new Size(280, 25);
            txt_numero.Name = "txt_numero";
            this.Controls.Add(txt_numero);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 200);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 245);
            txtResultado.Size = new Size(540, 160);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 415);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();
                if (!int.TryParse(txt_numero.Text, out int numero))
                {
                    MessageBox.Show("Ingrese un número entero válido para: Número N", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int suma = 0;
                for (int x = 1; x <= numero; x++)
                {
                    suma += x;
                    sb.AppendLine($"n{x}: {x}");
                }
                sb.AppendLine("");
                sb.AppendLine($"La suma de la serie es: {suma}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}