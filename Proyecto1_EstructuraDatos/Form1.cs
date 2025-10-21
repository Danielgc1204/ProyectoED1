using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Proyecto1_EstructuraDatos
{
    public partial class Form1 : Form

    {   

        public Form1()
        {
            InitializeComponent();
        }

         Desarrollo desarrollo = new Desarrollo(); // instancia de la clase Desarrollo

        private void Form1_Load(object sender, EventArgs e)
        {
            
            // agregar imagenes

            Image imagen1 = Image.FromFile(@"imagenes\galletas.png");
            boton1.BackgroundImage = imagen1;
            boton1.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen2 = Image.FromFile(@"imagenes\chocolate.png");
            boton2.BackgroundImage = imagen2;
            boton2.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen3 = Image.FromFile(@"imagenes\dona.png");
            boton3.BackgroundImage = imagen3;
            boton3.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen4 = Image.FromFile(@"imagenes\palomitas.png");
            boton4.BackgroundImage = imagen4;
            boton4.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen5 = Image.FromFile(@"imagenes\yoghurt.png");
            boton5.BackgroundImage = imagen5;
            boton5.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen6 = Image.FromFile(@"imagenes\sandwich.png");
            boton6.BackgroundImage = imagen6;
            boton6.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen7 = Image.FromFile(@"imagenes\dulce.png");
            boton7.BackgroundImage = imagen7;
            boton7.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen8 = Image.FromFile(@"imagenes\pretzel.png");
            boton8.BackgroundImage = imagen8;
            boton8.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen9 = Image.FromFile(@"imagenes\papas.png");
            boton9.BackgroundImage = imagen9;
            boton9.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen10 = Image.FromFile(@"imagenes\macaroons.png");
            boton10.BackgroundImage = imagen10;
            boton10.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen11 = Image.FromFile(@"imagenes\barra.png");
            boton11.BackgroundImage = imagen11;
            boton11.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen12 = Image.FromFile(@"imagenes\pastel.png");
            boton12.BackgroundImage = imagen12;
            boton12.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen13 = Image.FromFile(@"imagenes\paleta.png");
            boton13.BackgroundImage = imagen13;
            boton13.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen14 = Image.FromFile(@"imagenes\pan.png");
            boton14.BackgroundImage = imagen14;
            boton14.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen15 = Image.FromFile(@"imagenes\pancakes.png");
            boton15.BackgroundImage = imagen15;
            boton15.BackgroundImageLayout = ImageLayout.Stretch;
        }

        // llamar a la instancia de Desarrollo para encolar
        private void boton1_Click(object sender, EventArgs e)
        {
            desarrollo.encolar00();
        }

        private void boton2_Click(object sender, EventArgs e)
        {
            desarrollo.encolar01();
        }

        private void boton3_Click(object sender, EventArgs e)
        {
            desarrollo.encolar02();
        }

        private void boton4_Click(object sender, EventArgs e)
        {
            desarrollo.encolar03();
        }

        private void boton5_Click(object sender, EventArgs e)
        {
            desarrollo.encolar04();
        }

        private void boton6_Click(object sender, EventArgs e)
        {
            desarrollo.encolar05();
        }

        private void boton7_Click(object sender, EventArgs e)
        {
            desarrollo.encolar06();
        }

        private void boton8_Click(object sender, EventArgs e)
        {
            desarrollo.encolar07();
        }

        private void boton9_Click(object sender, EventArgs e)
        {
            desarrollo.encolar08();
        }

        private void boton10_Click(object sender, EventArgs e)
        {
            desarrollo.encolar09();
        }

        private void boton11_Click(object sender, EventArgs e)
        {
            desarrollo.encolar010();
        }

        private void boton12_Click(object sender, EventArgs e)
        {
            desarrollo.encolar011();
        }

        private void boton13_Click(object sender, EventArgs e)
        {
            desarrollo.encolar012();
        }

        private void boton14_Click(object sender, EventArgs e)
        {
            desarrollo.encolar013();
        }

        private void boton15_Click(object sender, EventArgs e)
        {
            desarrollo.encolar014();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(textBox1.Text, out int codigo))
            {
                MessageBox.Show("Ingrese un código válido.", "Error");
                return;
            }

            if (codigo < 1 || codigo > 15)
            {
                MessageBox.Show("Código fuera de rango. Use valores entre 0 y 15.", "Error");
                return;
            }

            
            if (!double.TryParse(txtMonto.Text, out double monto))
            {
                MessageBox.Show("Ingrese un monto válido.", "Error");
                return;
            }

            

            string resultado = desarrollo.ComprarProducto(codigo, monto);

            
            MessageBox.Show(resultado, "Compra");
        }
        
        private void button2_Click(object sender, EventArgs e)
        {

            string reporte = "";
            for (int i = 0; i < 15; i++)
            {
                string nombre = desarrollo.nombresProductos[i];
                int cantidad = desarrollo.obtenerCantidadEnCola(i);

                reporte += $"{nombre}: {cantidad} en stock.\n";
            }
            MessageBox.Show(reporte, "Reporte de Stock");
        }

       
    }
}
