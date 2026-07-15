using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj25 : Form
    {
        public FormEj25()
        {
            this.Text = "Ejercicio 25: Hipotenusa (Teorema de Pitágoras)";
            this.Size = new Size(600, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 25: Hipotenusa (Teorema de Pitágoras)";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que calcule el valor de la hipotenusa de un triángulo rectángulo, ingresando por el teclado sus catetos (Teorema de Pitágoras).";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_catetoa = new Label();
            lbl_catetoa.Text = "Cateto A:";
            lbl_catetoa.Location = new Point(30, 154);
            lbl_catetoa.AutoSize = true;
            this.Controls.Add(lbl_catetoa);

            TextBox txt_catetoa = new TextBox();
            txt_catetoa.Location = new Point(230, 150);
            txt_catetoa.Size = new Size(280, 25);
            txt_catetoa.Name = "txt_catetoa";
            this.Controls.Add(txt_catetoa);
            Label lbl_catetob = new Label();
            lbl_catetob.Text = "Cateto B:";
            lbl_catetob.Location = new Point(30, 189);
            lbl_catetob.AutoSize = true;
            this.Controls.Add(lbl_catetob);

            TextBox txt_catetob = new TextBox();
            txt_catetob.Location = new Point(230, 185);
            txt_catetob.Size = new Size(280, 25);
            txt_catetob.Name = "txt_catetob";
            this.Controls.Add(txt_catetob);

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
                if (!double.TryParse(txt_catetoa.Text, out double catetoa))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Cateto A", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_catetob.Text, out double catetob))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Cateto B", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2), 0.5), 2);
                sb.AppendLine($"La hipotenusa es: {hipotenusa}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}