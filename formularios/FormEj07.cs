using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj07 : Form
    {
        public FormEj07()
        {
            this.Text = "Ejercicio 7: Suma de salarios de varios trabajadores";
            this.Size = new Size(640, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 7: Suma de salarios de varios trabajadores";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Modificación del ejercicio de salario: dado un conjunto de trabajadores (horas trabajadas y tarifa de cada uno), obtener la suma de los salarios de todos.";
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

            var col_Horas = new DataGridViewTextBoxColumn();
            col_Horas.Name = "Horas";
            col_Horas.HeaderText = "Horas trabajadas";
            col_Horas.Width = 250;
            dgv.Columns.Add(col_Horas);
            var col_Tarifa = new DataGridViewTextBoxColumn();
            col_Tarifa.Name = "Tarifa";
            col_Tarifa.HeaderText = "Tarifa";
            col_Tarifa.Width = 250;
            dgv.Columns.Add(col_Tarifa);

            dgv.AllowUserToAddRows = true;
            dgv.RowCount = 5;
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
                double suma = 0;
                int contador = 0;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["Horas"].Value == null || row.Cells["Tarifa"].Value == null) continue;
                    if (!double.TryParse(row.Cells["Horas"].Value.ToString(), out double horas)) continue;
                    if (!double.TryParse(row.Cells["Tarifa"].Value.ToString(), out double tarifa)) continue;
                    contador++;
                    double salario = horas * tarifa;
                    sb.AppendLine($"Trabajador {contador}: salario = {salario}");
                    suma += salario;
                }
                sb.AppendLine("");
                sb.AppendLine($"La suma de los salarios es: {suma}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}