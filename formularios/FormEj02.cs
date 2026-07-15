using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public class FormEj02 : Form
    {
        public FormEj02()
        {
            this.Text = "Ejercicio 2: Descuento de sueldo por rangos";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 2: Descuento de sueldo por rangos";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "A un trabajador le descuentan de su sueldo el 10% si es menor o igual a 1000. Por encima de 1000 y hasta 2000, el 5% del adicional, y por encima de 2000 el 3% del adicional.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 55);
            this.Controls.Add(lblEnunciado);

            Label lbl_sueldo = new Label();
            lbl_sueldo.Text = "Sueldo:";
            lbl_sueldo.Location = new Point(30, 115);
            lbl_sueldo.AutoSize = true;
            this.Controls.Add(lbl_sueldo);

            TextBox txt_sueldo = new TextBox();
            txt_sueldo.Location = new Point(230, 111);
            txt_sueldo.Size = new Size(280, 25);
            this.Controls.Add(txt_sueldo);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 150);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 195);
            txtResultado.Size = new Size(540, 110);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 315);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();

                if (!double.TryParse(txt_sueldo.Text, out double sueldo))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Sueldo");
                    return;
                }

                double sueldoneto, descuento;
                if (sueldo < 0)
                {
                    sb.AppendLine("Error: el sueldo no puede ser negativo.");
                }
                else if (sueldo <= 1000)
                {
                    descuento = sueldo * 0.1;
                    sueldoneto = sueldo - descuento;
                    sb.AppendLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
                }
                else if (sueldo <= 2000)
                {
                    descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                    sueldoneto = sueldo - descuento;
                    sb.AppendLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
                }
                else
                {
                    descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
                    sueldoneto = sueldo - descuento;
                    sb.AppendLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
                }

                txtResultado.Text = sb.ToString();
            };
        }
    }
}