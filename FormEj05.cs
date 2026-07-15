using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj05 : Form
    {
        public FormEj05()
        {
            this.Text = "Ejercicio 5: Minutos a días, horas y minutos";
            this.Size = new Size(600, 505);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 5: Minutos a días, horas y minutos";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Dado un tiempo en minutos, calcular los días, horas y minutos que le corresponden.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_tiempo = new Label();
            lbl_tiempo.Text = "Tiempo en minutos:";
            lbl_tiempo.Location = new Point(30, 154);
            lbl_tiempo.AutoSize = true;
            this.Controls.Add(lbl_tiempo);

            TextBox txt_tiempo = new TextBox();
            txt_tiempo.Location = new Point(230, 150);
            txt_tiempo.Size = new Size(280, 25);
            txt_tiempo.Name = "txt_tiempo";
            this.Controls.Add(txt_tiempo);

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
                if (!int.TryParse(txt_tiempo.Text, out int tiempo))
                {
                    MessageBox.Show("Ingrese un número entero válido para: Tiempo en minutos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (tiempo >= 0)
                {
                    int dias = (tiempo - (tiempo % 60)) / 1440;
                    int x = tiempo % 1440;
                    int horas = (x - (x % 60)) / 60;
                    int minutos = x % 60;
                    sb.AppendLine($"Equivale a {dias} días con {horas} horas y {minutos} minutos");
                }
                else
                {
                    sb.AppendLine("El tiempo no puede ser negativo.");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}