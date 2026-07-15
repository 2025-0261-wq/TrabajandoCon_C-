using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj30 : Form
    {
        public FormEj30()
        {
            this.Text = "Ejercicio 30: Promedio de dos notas";
            this.Size = new Size(600, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 30: Promedio de dos notas";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Diseñar un formulario que permita ingresar dos notas y determine su promedio; debe mostrar un comentario indicando si el estudiante está aprobado o desaprobado.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_nota1 = new Label();
            lbl_nota1.Text = "Primera nota (0-20):";
            lbl_nota1.Location = new Point(30, 154);
            lbl_nota1.AutoSize = true;
            this.Controls.Add(lbl_nota1);

            TextBox txt_nota1 = new TextBox();
            txt_nota1.Location = new Point(230, 150);
            txt_nota1.Size = new Size(280, 25);
            txt_nota1.Name = "txt_nota1";
            this.Controls.Add(txt_nota1);
            Label lbl_nota2 = new Label();
            lbl_nota2.Text = "Segunda nota (0-20):";
            lbl_nota2.Location = new Point(30, 189);
            lbl_nota2.AutoSize = true;
            this.Controls.Add(lbl_nota2);

            TextBox txt_nota2 = new TextBox();
            txt_nota2.Location = new Point(230, 185);
            txt_nota2.Size = new Size(280, 25);
            txt_nota2.Name = "txt_nota2";
            this.Controls.Add(txt_nota2);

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
                if (!double.TryParse(txt_nota1.Text, out double nota1))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Primera nota (0-20)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_nota2.Text, out double nota2))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Segunda nota (0-20)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double promedio = (nota1 + nota2) / 2;
                if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
                {
                    sb.AppendLine($"Promedio: {promedio}");
                    sb.AppendLine(promedio >= 10.5 ? "Aprobado" : "Desaprobado");
                }
                else
                {
                    sb.AppendLine("Error: las notas ingresadas no se encuentran en la escala vigesimal (0-20).");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}