using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj08 : Form
    {
        public FormEj08()
        {
            this.Text = "Ejercicio 8: Salario simple";
            this.Size = new Size(600, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 8: Salario simple";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Dadas las horas trabajadas de una persona y la tarifa de pago, calcular su salario e imprimirlo.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_horastrabajadas = new Label();
            lbl_horastrabajadas.Text = "Horas trabajadas:";
            lbl_horastrabajadas.Location = new Point(30, 154);
            lbl_horastrabajadas.AutoSize = true;
            this.Controls.Add(lbl_horastrabajadas);

            TextBox txt_horastrabajadas = new TextBox();
            txt_horastrabajadas.Location = new Point(230, 150);
            txt_horastrabajadas.Size = new Size(280, 25);
            txt_horastrabajadas.Name = "txt_horastrabajadas";
            this.Controls.Add(txt_horastrabajadas);
            Label lbl_tarifa = new Label();
            lbl_tarifa.Text = "Tarifa:";
            lbl_tarifa.Location = new Point(30, 189);
            lbl_tarifa.AutoSize = true;
            this.Controls.Add(lbl_tarifa);

            TextBox txt_tarifa = new TextBox();
            txt_tarifa.Location = new Point(230, 185);
            txt_tarifa.Size = new Size(280, 25);
            txt_tarifa.Name = "txt_tarifa";
            this.Controls.Add(txt_tarifa);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 235);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 280);
            txtResultado.Size = new Size(540, 160);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 450);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();
                if (!double.TryParse(txt_horastrabajadas.Text, out double horastrabajadas))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Horas trabajadas", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_tarifa.Text, out double tarifa))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Tarifa", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double salario = horastrabajadas * tarifa;
                sb.AppendLine($"El salario del trabajador es: {salario}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}