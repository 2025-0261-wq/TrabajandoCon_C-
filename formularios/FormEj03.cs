using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj03 : Form
    {
        public FormEj03()
        {
            this.Text = "Ejercicio 3: Descuento por monto";
            this.Size = new Size(600, 505);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 3: Descuento por monto";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Dado un monto, calcular el descuento considerando que por encima de 100 el descuento es el 10% y por debajo (o igual) de 100 el descuento es el 20%.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_monto = new Label();
            lbl_monto.Text = "Monto:";
            lbl_monto.Location = new Point(30, 154);
            lbl_monto.AutoSize = true;
            this.Controls.Add(lbl_monto);

            TextBox txt_monto = new TextBox();
            txt_monto.Location = new Point(230, 150);
            txt_monto.Size = new Size(280, 25);
            txt_monto.Name = "txt_monto";
            this.Controls.Add(txt_monto);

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
                if (!double.TryParse(txt_monto.Text, out double monto))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Monto", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double descuento;
                if (monto > 100)
                {
                    descuento = monto * 0.1;
                    sb.AppendLine($"El monto {monto} tiene un descuento del {descuento}");
                }
                else if (monto > 0)
                {
                    descuento = monto * 0.2;
                    sb.AppendLine($"El monto {monto} tiene un descuento del {descuento}");
                }
                else
                {
                    sb.AppendLine("Error: el monto no puede ser negativo.");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}