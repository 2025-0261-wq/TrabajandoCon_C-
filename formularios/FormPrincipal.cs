using System;
using System.Drawing;
using System.Windows.Forms;

namespace formularios
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            this.Text = "30 Ejercicios de C# - Menú Principal";
            this.Size = new Size(650, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Selecciona un ejercicio";
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            Panel panel = new Panel();
            panel.Location = new Point(20, 55);
            panel.Size = new Size(600, 480);
            panel.AutoScroll = true;
            panel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panel);

            string[] titulos = new string[]
            {
                "1: Salario con horas extra",
                "2: Descuento de sueldo por rangos",
                "3: Descuento por monto",
                "4: Segundos restantes para un minuto",
                "5: Minutos a dias, horas y minutos",
                "6: Suma de los N primeros naturales",
                "7: Suma de salarios de varios trabajadores",
                "8: Salario simple",
                "9: Notas aprobadas y desaprobadas",
                "10: Suma de los digitos de un numero",
                "11: Factura con IVA y descuento",
                "12: Conteo de pares, impares, positivos y negativos",
                "13: Factorial de un numero",
                "14: Media de 100 numeros",
                "15: Suma y producto de pares (20 a 30)",
                "16: Clasificacion de personas por deporte",
                "17: Sistema de claves para una fiesta",
                "18: Primera vocal ingresada",
                "19: Numero con o sin parte fraccionaria",
                "20: Solucion de ecuacion cuadratica",
                "21: Diez procesos aritmeticos",
                "22: Cubo y raiz cuadrada",
                "23: Operaciones hasta ingresar cero",
                "24: Area de un triangulo",
                "25: Hipotenusa (Teorema de Pitagoras)",
                "26: Circunferencia, circulo y esfera",
                "27: Consumos de un restaurante",
                "28: Suma de serie desde el numero 8",
                "29: Caja de la compañia Barner",
                "30: Promedio de dos notas"
            };

            int columnas = 2;
            int anchoBoton = 275;
            int altoBoton = 38;
            int espacio = 8;

            for (int i = 0; i < titulos.Length; i++)
            {
                int fila = i / columnas;
                int col = i % columnas;
                int numeroEjercicio = i + 1;

                Button btn = new Button();
                btn.Text = "Ejercicio " + titulos[i];
                btn.Location = new Point(col * (anchoBoton + espacio) + 5, fila * (altoBoton + espacio) + 5);
                btn.Size = new Size(anchoBoton, altoBoton);
                btn.TextAlign = ContentAlignment.MiddleLeft;

                btn.Click += (s, e) => { AbrirEjercicio(numeroEjercicio); };

                panel.Controls.Add(btn);
            }

            Button btnSalir = new Button();
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(20, 545);
            btnSalir.Size = new Size(600, 35);
            btnSalir.Click += (s, e) => { Application.Exit(); };
            this.Controls.Add(btnSalir);
        }

        private void AbrirEjercicio(int numero)
        {
            switch (numero)
            {
                case 1: new FormEj01().ShowDialog(); break;
                case 2: new FormEj02().ShowDialog(); break;
                case 3: new FormEj03().ShowDialog(); break;
                case 4: new FormEj04().ShowDialog(); break;
                case 5: new FormEj05().ShowDialog(); break;
                case 6: new FormEj06().ShowDialog(); break;
                case 7: new FormEj07().ShowDialog(); break;
                case 8: new FormEj08().ShowDialog(); break;
                case 9: new FormEj09().ShowDialog(); break;
                case 10: new FormEj10().ShowDialog(); break;
                case 11: new FormEj11().ShowDialog(); break;
                case 12: new FormEj12().ShowDialog(); break;
                case 13: new FormEj13().ShowDialog(); break;
                case 14: new FormEj14().ShowDialog(); break;
                case 15: new FormEj15().ShowDialog(); break;
                case 16: new FormEj16().ShowDialog(); break;
                case 17: new FormEj17().ShowDialog(); break;
                case 18: new FormEj18().ShowDialog(); break;
                case 19: new FormEj19().ShowDialog(); break;
                case 20: new FormEj20().ShowDialog(); break;
                case 21: new FormEj21().ShowDialog(); break;
                case 22: new FormEj22().ShowDialog(); break;
                case 23: new FormEj23().ShowDialog(); break;
                case 24: new FormEj24().ShowDialog(); break;
                case 25: new FormEj25().ShowDialog(); break;
                case 26: new FormEj26().ShowDialog(); break;
                case 27: new FormEj27().ShowDialog(); break;
                case 28: new FormEj28().ShowDialog(); break;
                case 29: new FormEj29().ShowDialog(); break;
                case 30: new FormEj30().ShowDialog(); break;
                default:
                    MessageBox.Show("El ejercicio " + numero + " todavía no está implementado.",
                        "Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }
    }
}