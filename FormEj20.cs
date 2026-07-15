using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj20 : Form
    {
        public FormEj20()
        {
            this.Text = "Ejercicio 20: Solución de ecuación cuadrática";
            this.Size = new Size(600, 575);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 20: Solución de ecuación cuadrática";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Elaborar un programa que calcule las soluciones de la ecuación cuadrática ax² + bx + c = 0, incluyendo las soluciones imaginarias.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_coefA = new Label();
            lbl_coefA.Text = "Coeficiente a:";
            lbl_coefA.Location = new Point(30, 154);
            lbl_coefA.AutoSize = true;
            this.Controls.Add(lbl_coefA);

            TextBox txt_coefA = new TextBox();
            txt_coefA.Location = new Point(230, 150);
            txt_coefA.Size = new Size(280, 25);
            txt_coefA.Name = "txt_coefA";
            this.Controls.Add(txt_coefA);
            Label lbl_coefB = new Label();
            lbl_coefB.Text = "Coeficiente b:";
            lbl_coefB.Location = new Point(30, 189);
            lbl_coefB.AutoSize = true;
            this.Controls.Add(lbl_coefB);

            TextBox txt_coefB = new TextBox();
            txt_coefB.Location = new Point(230, 185);
            txt_coefB.Size = new Size(280, 25);
            txt_coefB.Name = "txt_coefB";
            this.Controls.Add(txt_coefB);
            Label lbl_coefC = new Label();
            lbl_coefC.Text = "Coeficiente c:";
            lbl_coefC.Location = new Point(30, 224);
            lbl_coefC.AutoSize = true;
            this.Controls.Add(lbl_coefC);

            TextBox txt_coefC = new TextBox();
            txt_coefC.Location = new Point(230, 220);
            txt_coefC.Size = new Size(280, 25);
            txt_coefC.Name = "txt_coefC";
            this.Controls.Add(txt_coefC);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 270);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 315);
            txtResultado.Size = new Size(540, 160);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 485);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();
                if (!double.TryParse(txt_coefA.Text, out double coefA))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Coeficiente a", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_coefB.Text, out double coefB))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Coeficiente b", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_coefC.Text, out double coefC))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Coeficiente c", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (coefA == 0)
                {
                    sb.AppendLine("Esta no es una ecuación cuadrática, el coeficiente 'a' debe ser diferente de 0.");
                }
                else
                {
                    double disc = Math.Pow(coefB, 2) - 4 * coefA * coefC;
                    if (disc > 0)
                    {
                        double s1 = Math.Round((-coefB + Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                        double s2 = Math.Round((-coefB - Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                        sb.AppendLine($"El discriminante es positivo. Soluciones: x1 = {s1} y x2 = {s2}");
                    }
                    else if (disc == 0)
                    {
                        double s3 = Math.Round(-coefB / (2 * coefA), 2);
                        sb.AppendLine($"El discriminante es 0. Solución única: x = {s3}");
                    }
                    else
                    {
                        double raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                        double raizimag1 = Math.Round(Math.Sqrt(4 * coefA * coefC - Math.Pow(coefB, 2)) / (2 * coefA), 4);
                        sb.AppendLine($"El discriminante es {disc}. Raíces imaginarias: x1 = {raiz1}+i({raizimag1}) , x2 = {raiz1}+i(-{raizimag1})");
                    }
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}