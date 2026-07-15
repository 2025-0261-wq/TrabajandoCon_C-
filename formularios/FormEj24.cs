using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj24 : Form
    {
        public FormEj24()
        {
            this.Text = "Ejercicio 24: Área de un triángulo";
            this.Size = new Size(600, 575);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 24: Área de un triángulo";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que permita calcular el área de un triángulo cualquiera donde los valores de los lados son ingresados por el teclado.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_ladoa = new Label();
            lbl_ladoa.Text = "Lado A:";
            lbl_ladoa.Location = new Point(30, 154);
            lbl_ladoa.AutoSize = true;
            this.Controls.Add(lbl_ladoa);

            TextBox txt_ladoa = new TextBox();
            txt_ladoa.Location = new Point(230, 150);
            txt_ladoa.Size = new Size(280, 25);
            txt_ladoa.Name = "txt_ladoa";
            this.Controls.Add(txt_ladoa);
            Label lbl_ladob = new Label();
            lbl_ladob.Text = "Lado B:";
            lbl_ladob.Location = new Point(30, 189);
            lbl_ladob.AutoSize = true;
            this.Controls.Add(lbl_ladob);

            TextBox txt_ladob = new TextBox();
            txt_ladob.Location = new Point(230, 185);
            txt_ladob.Size = new Size(280, 25);
            txt_ladob.Name = "txt_ladob";
            this.Controls.Add(txt_ladob);
            Label lbl_ladoc = new Label();
            lbl_ladoc.Text = "Lado C:";
            lbl_ladoc.Location = new Point(30, 224);
            lbl_ladoc.AutoSize = true;
            this.Controls.Add(lbl_ladoc);

            TextBox txt_ladoc = new TextBox();
            txt_ladoc.Location = new Point(230, 220);
            txt_ladoc.Size = new Size(280, 25);
            txt_ladoc.Name = "txt_ladoc";
            this.Controls.Add(txt_ladoc);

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
                if (!double.TryParse(txt_ladoa.Text, out double ladoa))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Lado A", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_ladob.Text, out double ladob))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Lado B", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_ladoc.Text, out double ladoc))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Lado C", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double sm = (ladoa + ladob + ladoc) / 2;
                double areaTriangulo = Math.Round(Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm * (sm - ladoc), 0.5), 2);
                sb.AppendLine($"El área del triángulo es: {areaTriangulo}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}