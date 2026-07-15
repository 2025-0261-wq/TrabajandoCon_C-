using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormEj17 : Form
    {
        public FormEj17()
        {
            this.Text = "Ejercicio 17: Sistema de claves para una fiesta";
            this.Size = new Size(600, 645);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Ejercicio 17: Sistema de claves para una fiesta";
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Label lblEnunciado = new Label();
            lblEnunciado.Text = "Braulio organiza una fiesta en la cual una computadora controla el ingreso mediante 5 claves. Si se ingresa al menos una clave incorrecta se mostrará \"TE EQUIVOCASTE DE FIESTA\" y no se permitirá el ingreso. Si las 5 claves son correctas se mostrará \"BIENVENIDO A LA FIESTA\". Las claves son: 1:\"tienes\" 2:\"que ser\" 3:\"invitado\" 4:\"para\" 5:\"ingresar\"";
            lblEnunciado.Location = new Point(20, 45);
            lblEnunciado.Size = new Size(540, 90);
            this.Controls.Add(lblEnunciado);

            Label lbl_c1 = new Label();
            lbl_c1.Text = "Primera clave:";
            lbl_c1.Location = new Point(30, 154);
            lbl_c1.AutoSize = true;
            this.Controls.Add(lbl_c1);

            TextBox txt_c1 = new TextBox();
            txt_c1.Location = new Point(230, 150);
            txt_c1.Size = new Size(280, 25);
            txt_c1.Name = "txt_c1";
            this.Controls.Add(txt_c1);
            Label lbl_c2 = new Label();
            lbl_c2.Text = "Segunda clave:";
            lbl_c2.Location = new Point(30, 189);
            lbl_c2.AutoSize = true;
            this.Controls.Add(lbl_c2);

            TextBox txt_c2 = new TextBox();
            txt_c2.Location = new Point(230, 185);
            txt_c2.Size = new Size(280, 25);
            txt_c2.Name = "txt_c2";
            this.Controls.Add(txt_c2);
            Label lbl_c3 = new Label();
            lbl_c3.Text = "Tercera clave:";
            lbl_c3.Location = new Point(30, 224);
            lbl_c3.AutoSize = true;
            this.Controls.Add(lbl_c3);

            TextBox txt_c3 = new TextBox();
            txt_c3.Location = new Point(230, 220);
            txt_c3.Size = new Size(280, 25);
            txt_c3.Name = "txt_c3";
            this.Controls.Add(txt_c3);
            Label lbl_c4 = new Label();
            lbl_c4.Text = "Cuarta clave:";
            lbl_c4.Location = new Point(30, 259);
            lbl_c4.AutoSize = true;
            this.Controls.Add(lbl_c4);

            TextBox txt_c4 = new TextBox();
            txt_c4.Location = new Point(230, 255);
            txt_c4.Size = new Size(280, 25);
            txt_c4.Name = "txt_c4";
            this.Controls.Add(txt_c4);
            Label lbl_c5 = new Label();
            lbl_c5.Text = "Quinta clave:";
            lbl_c5.Location = new Point(30, 294);
            lbl_c5.AutoSize = true;
            this.Controls.Add(lbl_c5);

            TextBox txt_c5 = new TextBox();
            txt_c5.Location = new Point(230, 290);
            txt_c5.Size = new Size(280, 25);
            txt_c5.Name = "txt_c5";
            this.Controls.Add(txt_c5);

            Button btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(230, 340);
            btnCalcular.Size = new Size(140, 32);
            this.Controls.Add(btnCalcular);

            TextBox txtResultado = new TextBox();
            txtResultado.Location = new Point(20, 385);
            txtResultado.Size = new Size(540, 160);
            txtResultado.Multiline = true;
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Font = new Font("Consolas", 9.5F);
            this.Controls.Add(txtResultado);

            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(20, 555);
            btnCerrar.Size = new Size(540, 32);
            btnCerrar.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnCerrar);

            btnCalcular.Click += (s, e) =>
            {
                var sb = new System.Text.StringBuilder();

                if (txt_c1.Text.Trim().ToLower() != "tienes")
                {
                    sb.AppendLine("TE EQUIVOCASTE DE FIESTA");
                }
                else if (txt_c2.Text.Trim().ToLower() != "que ser")
                {
                    sb.AppendLine("TE EQUIVOCASTE DE FIESTA");
                }
                else if (txt_c3.Text.Trim().ToLower() != "invitado")
                {
                    sb.AppendLine("TE EQUIVOCASTE DE FIESTA");
                }
                else if (txt_c4.Text.Trim().ToLower() != "para")
                {
                    sb.AppendLine("TE EQUIVOCASTE DE FIESTA");
                }
                else if (txt_c5.Text.Trim().ToLower() != "ingresar")
                {
                    sb.AppendLine("TE EQUIVOCASTE DE FIESTA");
                }
                else
                {
                    sb.AppendLine("BIENVENIDO A LA FIESTA");
                }
                txtResultado.Text = sb.ToString();
            };
        }
    }
}