using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static formularios.Utilidades;

namespace formularios
{
    public partial class FormEj22 : Form
    {
        public FormEj22()
        {
            this.Text = "Ejercicio 22: Cubo y raíz cuadrada";
            this.Size = new Size(620, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 22: Cubo y raíz cuadrada";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que imprima el cubo y la raíz cuadrada de un número ingresado; el proceso debe ser repetitivo y terminar cuando se ingrese el valor 0.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(560, 80);
            this.Controls.Add(lblEnunciado);

            Label lblAyuda = new Label();
            lblAyuda.Text = "Ingrese los valores separados por espacio, coma o salto de linea:";
            lblAyuda.Location = new Point(20, 128);
            lblAyuda.AutoSize = true;
            this.Controls.Add(lblAyuda);

            TextBox txtBulk = new TextBox();
            txtBulk.Location = new Point(20, 152);
            txtBulk.Size = new Size(560, 110);
            txtBulk.Multiline = true;
            txtBulk.ScrollBars = ScrollBars.Vertical;
            txtBulk.Name = "txtBulk";
            this.Controls.Add(txtBulk);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 272);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 314);
            txtResultado.Size = new Size(560, 150);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 474);
            btnCerrar.Size = new Size(560, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();
                var numeros = ParseNumeros(txtBulk.Text);
                int proceso = 0;
                foreach (var numero in numeros)
                {
                    if (numero == 0) break;
                    proceso++;
                    double cubo = Math.Pow(numero, 3);
                    string raizTxt = numero >= 0 ? Math.Round(Math.Pow(numero, 0.5), 2).ToString() : "no definida (número negativo)";
                    sb.AppendLine($"Proceso N°{proceso}: el cubo de {numero} es {cubo}. La raíz cuadrada es {raizTxt}");
                }
                sb.AppendLine("");
                sb.AppendLine("Final del proceso");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}