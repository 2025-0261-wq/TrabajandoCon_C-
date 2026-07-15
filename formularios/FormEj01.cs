using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public class FormEj01 : Form
    {
        public FormEj01()
        {
            this.Text = "Ejercicio 1: Salario con horas extra";
            this.Size = new Size(600, 470);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 1: Salario con horas extra";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "A un trabajador le pagan según sus horas y una tarifa de pago por hora. Si la cantidad de horas trabajadas es mayor a 40, la tarifa se incrementa un 50% para las horas extra. Calcular el salario.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 60);
            this.Controls.Add(lblEnunciado);

            Label lbl_horas = new Label();
            lbl_horas.Text = "Horas trabajadas:";
            lbl_horas.Location = new Point(30, 120);
            lbl_horas.AutoSize = true;
            this.Controls.Add(lbl_horas);

            TextBox txt_horastrabajadas = new TextBox();
            txt_horastrabajadas.Location = new Point(230, 116);
            txt_horastrabajadas.Size = new Size(280, 25);
            this.Controls.Add(txt_horastrabajadas);

            Label lbl_tarifa = new Label();
            lbl_tarifa.Text = "Tarifa por hora:";
            lbl_tarifa.Location = new Point(30, 155);
            lbl_tarifa.AutoSize = true;
            this.Controls.Add(lbl_tarifa);

            TextBox txt_tarifa = new TextBox();
            txt_tarifa.Location = new Point(230, 151);
            txt_tarifa.Size = new Size(280, 25);
            this.Controls.Add(txt_tarifa);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 195);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 240);
            txtResultado.Size = new Size(540, 130);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 385);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();

                if (!double.TryParse(txt_horastrabajadas.Text, out double horastrabajadas))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Horas trabajadas");
                    return;
                }
                if (!double.TryParse(txt_tarifa.Text, out double tarifa))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Tarifa por hora");
                    return;
                }

                double salario, horasextra, tarifaextra;
                if (horastrabajadas < 0)
                {
                    sb.AppendLine("Error: las horas trabajadas no pueden ser negativas.");
                }
                else if (horastrabajadas <= 40)
                {
                    salario = horastrabajadas * tarifa;
                    sb.AppendLine($"El salario es: {salario}");
                }
                else
                {
                    horasextra = horastrabajadas - 40;
                    tarifaextra = tarifa + 0.5 * tarifa;
                    salario = horasextra * tarifaextra + 40 * tarifa;
                    sb.AppendLine($"El salario es: {salario}");
                }

                txtResultado.Text = sb.ToString();
            };
        }
    }
}