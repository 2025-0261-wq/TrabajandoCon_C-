using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj04 : Form
    {
        public FormEj04()
        {
            this.Text = "Ejercicio 4: Segundos restantes para un minuto";
            this.Size = new Size(600, 505);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 4: Segundos restantes para un minuto";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Dado un tiempo en segundos, calcular los segundos restantes que le corresponden para convertirse exactamente en minutos.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_tiemposegundos = new Label();
            lbl_tiemposegundos.Text = "Tiempo en segundos:";
            lbl_tiemposegundos.Location = new Point(30, 154);
            lbl_tiemposegundos.AutoSize = true;
            this.Controls.Add(lbl_tiemposegundos);

            TextBox txt_tiemposegundos = new TextBox();
            txt_tiemposegundos.Location = new Point(230, 150);
            txt_tiemposegundos.Size = new Size(280, 25);
            txt_tiemposegundos.Name = "txt_tiemposegundos";
            this.Controls.Add(txt_tiemposegundos);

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
                if (!int.TryParse(txt_tiemposegundos.Text, out int tiemposegundos))
                {
                    MessageBox.Show("Ingrese un número entero válido para: Tiempo en segundos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int segRestantes;
                if (tiemposegundos < 60 && tiemposegundos > 0)
                {
                    segRestantes = 60 - tiemposegundos;
                    sb.AppendLine($"Le faltan {segRestantes} segundos para convertirse en minuto");
                }
                else if (tiemposegundos >= 60)
                {
                    int minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;
                    segRestantes = tiemposegundos % 60;
                    sb.AppendLine($"Equivale a {minutos} minutos y le faltan {segRestantes} segundos para convertirse en minuto");
                }
                else
                {
                    sb.AppendLine("La cantidad de segundos debe ser un número positivo.");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}