using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj16 : Form
    {
        public FormEj16()
        {
            this.Text = "Ejercicio 16: Clasificación de personas por deporte";
            this.Size = new Size(640, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 16: Clasificación de personas por deporte";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Hacer un programa que clasifique personas según el deporte que practican. Los deportes son: ajedrez, fútbol, vóley y básquet.";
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

            var col_Deporte = new DataGridViewComboBoxColumn();
            col_Deporte.Name = "Deporte";
            col_Deporte.HeaderText = "Deporte";
            col_Deporte.Items.AddRange(new object[] { "ajedrez", "futbol", "voley", "basquet" });
            col_Deporte.Width = 250;
            dgv.Columns.Add(col_Deporte);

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
                int vole = 0, fut = 0, aje = 0, basq = 0;
                int contador = 0;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    var val = row.Cells["Deporte"].Value;
                    if (val == null) continue;
                    string deporte = val.ToString().ToLower().Trim();
                    contador++;
                    if (deporte == "voley") vole++;
                    else if (deporte == "futbol") fut++;
                    else if (deporte == "basquet") basq++;
                    else if (deporte == "ajedrez") aje++;
                    else sb.AppendLine($"Alumno {contador}: deporte no válido ({deporte})");
                }
                sb.AppendLine("");
                sb.AppendLine($"Cantidad de vóley: {vole}");
                sb.AppendLine($"Cantidad de fútbol: {fut}");
                sb.AppendLine($"Cantidad de básquet: {basq}");
                sb.AppendLine($"Cantidad de ajedrez: {aje}");
                txtResultado.Text = sb.ToString();
            };
        }
    }
}