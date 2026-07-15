using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj09 : Form
    {
        public FormEj09()
        {
            this.Text = "Ejercicio 9: Notas aprobadas y desaprobadas";
            this.Size = new Size(640, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 9: Notas aprobadas y desaprobadas";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Dado un conjunto de N notas de un estudiante, calcular: cuántas notas están desaprobadas, cuántas aprobadas, el promedio general de notas, y el promedio de notas aprobadas y desaprobadas.";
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

            var col_Nota = new DataGridViewTextBoxColumn();
            col_Nota.Name = "Nota";
            col_Nota.HeaderText = "Nota (0-20)";
            col_Nota.Width = 250;
            dgv.Columns.Add(col_Nota);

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
                double ca = 0, cd = 0, acumuladas = 0, acumuladasapro = 0, acumuladasdesapro = 0;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["Nota"].Value == null) continue;
                    if (!double.TryParse(row.Cells["Nota"].Value.ToString(), out double nota)) continue;
                    if (nota <= 10.5 && nota >= 0)
                    {
                        cd++;
                        acumuladasdesapro += nota;
                    }
                    else if (nota > 10.5 && nota < 20)
                    {
                        ca++;
                        acumuladasapro += nota;
                    }
                    acumuladas += nota;
                }
                double totalNotas = cd + ca;
                if (totalNotas == 0)
                {
                    sb.AppendLine("No se ingresaron notas válidas.");
                }
                else
                {
                    double promedioaprobadas = ca > 0 ? Math.Round(acumuladasapro / ca, 1) : 0;
                    double promediodesaprobadas = cd > 0 ? Math.Round(acumuladasdesapro / cd, 1) : 0;
                    double promedio = Math.Round(acumuladas / totalNotas, 1);
                    sb.AppendLine($"La cantidad de notas desaprobadas es: {cd}");
                    sb.AppendLine($"La cantidad de notas aprobadas es: {ca}");
                    sb.AppendLine($"El promedio de las notas aprobadas es: {promedioaprobadas}");
                    sb.AppendLine($"El promedio de las notas desaprobadas es: {promediodesaprobadas}");
                    sb.AppendLine($"El promedio final es: {promedio}");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}