using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj21 : Form
    {
        public FormEj21()
        {
            this.Text = "Ejercicio 21: Diez procesos aritméticos";
            this.Size = new Size(640, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 21: Diez procesos aritméticos";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que al ingresar 2 números calcule la suma, resta, multiplicación y división. El proceso debe terminar cuando se hayan realizado 10 procesos (uso de contadores).";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(580, 70);
            this.Controls.Add(lblEnunciado);

            Label lblAyuda = new Label();
            lblAyuda.Text = "Agregue filas con los datos necesarios y presione Calcular. Puede agregar o quitar filas segun necesite.";
            lblAyuda.Location = new Point(20, 118);
            lblAyuda.AutoSize = true;
            lblAyuda.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.Controls.Add(lblAyuda);

            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(20, 145);
            dgv.Size = new Size(580, 220);
            dgv.Name = "dgv";
            dgv.AllowUserToDeleteRows = true;

            var col_Num1 = new DataGridViewTextBoxColumn();
            col_Num1.Name = "Num1";
            col_Num1.HeaderText = "Número 1";
            col_Num1.Width = 250;
            dgv.Columns.Add(col_Num1);
            var col_Num2 = new DataGridViewTextBoxColumn();
            col_Num2.Name = "Num2";
            col_Num2.HeaderText = "Número 2";
            col_Num2.Width = 250;
            dgv.Columns.Add(col_Num2);

            dgv.AllowUserToAddRows = false;
            dgv.RowCount = 10;
            this.Controls.Add(dgv);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 375);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 415);
            txtResultado.Size = new Size(580, 130);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 555);
            btnCerrar.Size = new Size(580, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();
                int proceso = 0;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells["Num1"].Value == null || row.Cells["Num2"].Value == null) continue;
                    if (!double.TryParse(row.Cells["Num1"].Value.ToString(), out double num1)) continue;
                    if (!double.TryParse(row.Cells["Num2"].Value.ToString(), out double num2)) continue;
                    proceso++;
                    double suma = num1 + num2;
                    double resta = num1 - num2;
                    double mult = num1 * num2;
                    string divTxt = num2 != 0 ? Math.Round(num1 / num2, 2).ToString() : "indefinida (división entre 0)";
                    sb.AppendLine($"Proceso N°{proceso}: suma={suma}, resta={resta}, multiplicación={mult}, división={divTxt}");
                }
                sb.AppendLine("");
                sb.AppendLine("Final del proceso");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}