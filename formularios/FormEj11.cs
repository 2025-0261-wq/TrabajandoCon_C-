using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj11 : Form
    {
        public FormEj11()
        {
            this.Text = "Ejercicio 11: Factura con IVA y descuento";
            this.Size = new Size(600, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 11: Factura con IVA y descuento";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Escribir el algoritmo que permita emitir la factura correspondiente a la compra de un artículo, del que se adquieren una o varias unidades. El IVA es del 15% y si el precio bruto (precio venta + IVA) es mayor de 50 se debe realizar un descuento del 5%.";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_precio = new Label();
            lbl_precio.Text = "Precio unitario:";
            lbl_precio.Location = new Point(30, 154);
            lbl_precio.AutoSize = true;
            this.Controls.Add(lbl_precio);

            TextBox txt_precio = new TextBox();
            txt_precio.Location = new Point(230, 150);
            txt_precio.Size = new Size(280, 25);
            txt_precio.Name = "txt_precio";
            this.Controls.Add(txt_precio);
            Label lbl_numeroarticulos = new Label();
            lbl_numeroarticulos.Text = "Número de artículos:";
            lbl_numeroarticulos.Location = new Point(30, 189);
            lbl_numeroarticulos.AutoSize = true;
            this.Controls.Add(lbl_numeroarticulos);

            TextBox txt_numeroarticulos = new TextBox();
            txt_numeroarticulos.Location = new Point(230, 185);
            txt_numeroarticulos.Size = new Size(280, 25);
            txt_numeroarticulos.Name = "txt_numeroarticulos";
            this.Controls.Add(txt_numeroarticulos);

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
                if (!double.TryParse(txt_precio.Text, out double precio))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Precio unitario", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!double.TryParse(txt_numeroarticulos.Text, out double numeroarticulos))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para: Número de artículos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double precioventa = precio * numeroarticulos;
                double iva = Math.Round(precioventa * 0.15, 2);
                double preciobruto = precioventa + iva;
                double descuento = preciobruto >= 50 ? Math.Round((preciobruto * 5) / 100, 2) : 0;
                double totalpagar = preciobruto - descuento;
                sb.AppendLine("Datos de la factura");
                sb.AppendLine($"Precio de venta: {precioventa}");
                sb.AppendLine($"Impuesto sobre el valor añadido (IVA): {iva}");
                sb.AppendLine($"Precio bruto: {preciobruto}");
                sb.AppendLine($"Descuento: {descuento}");
                sb.AppendLine($"Total a pagar: {totalpagar}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}