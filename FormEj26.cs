using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj26 : Form
    {
        public FormEj26()
        {
            this.Text = "Ejercicio 26: Circunferencia, círculo y esfera";
            this.Size = new Size(600, 505);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 26: Circunferencia, círculo y esfera";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que calcule la longitud de la circunferencia, el área del círculo y el volumen de la esfera para un radio ingresado por el teclado.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_radio = new Label();
            lbl_radio.Text = "Radio:";
            lbl_radio.Location = new Point(30, 154);
            lbl_radio.AutoSize = true;
            this.Controls.Add(lbl_radio);

            TextBox txt_radio = new TextBox();
            txt_radio.Location = new Point(230, 150);
            txt_radio.Size = new Size(280, 25);
            txt_radio.Name = "txt_radio";
            this.Controls.Add(txt_radio);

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
                if (!double.TryParse(txt_radio.Text, out double radio))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Radio", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double pi = 3.14;
                double longitud = 2 * pi * radio;
                double area = Math.Round(pi * Math.Pow(radio, 2), 2);
                double volumen = Math.Round((4.0 / 3) * pi * Math.Pow(radio, 3), 2);
                sb.AppendLine($"Longitud de la circunferencia: {longitud}");
                sb.AppendLine($"Área del círculo: {area}");
                sb.AppendLine($"Volumen de la esfera: {volumen}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}