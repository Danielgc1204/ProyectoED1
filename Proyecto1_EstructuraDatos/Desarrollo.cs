using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto1_EstructuraDatos
{
    internal class Desarrollo
    {
        //matriz con cola
        public int[,] matriz = new int[3, 5];

        public Queue<int>[,] cola = new Queue<int>[1, 15];

        public string[] nombresProductos = new string[15]
        {
            "Galletas", "Chocolate", "Dona", "Palomitas", "Yogurt",
            "Sandwich", "Dulce", "Pretzel", "Papas", "Macaroons",
            "Barrita Energetica", "Cupcake", "Paleta", "Pan", "Pancakes"
        };

        public int[] preciosProductos = new int[15]
        {
            250, 300, 500, 900, 870,
            2000, 50, 250, 525, 425,
            1500, 750, 1200, 500, 1800
        };

        public int cantidadEnCola(int indice)
        {
            return cola[0, indice].Count;
        }

        public string ComprarProducto(int codigo, double montoIngresado)
        {
            int indice = codigo - 1;
       

            if (indice < 0 || indice >= 15)
            {
                return "Código de producto inválido.";
            }

            int stock = cola[0, indice].Count;
            double precio = preciosProductos[indice];
            string nombreProducto = nombresProductos[indice];

            if (stock <= 0)
            {
                return $"{nombreProducto} está agotado.";
            }

            if (montoIngresado < precio)
            {
                return $"Pago Declinado. El precio de {nombreProducto} es de {precio} colones.";
            }

            cola[0, indice].Dequeue();

            float cambio = (float)(montoIngresado - precio);
            return $"Compra exitosa de {nombreProducto}. \n Precio: {precio}. \n Monto Pagado: {montoIngresado}\n Su cambio es de {cambio} colones.\n {nombreProducto} restante en stock: {cola[0, indice].Count}";
        }
        
        public Desarrollo()
        {
            for (int i = 0; i < 1; i++) // solo una fila
            {
                for (int j = 0; j < 15; j++) // 15 columnas
                {
                    cola[i, j] = new Queue<int>();
                }
            }
        }

        public void encolar00() // encolar producto1
        {
            cola[0, 0].Enqueue(1);
            MessageBox.Show($" Galletas: {cola[0, 0].Count}");
        }

        public void encolar01() // encolar producto2
        {

            cola[0, 1].Enqueue(1);
            MessageBox.Show($" Chocolate: {cola[0, 1].Count}");
        }
        public void encolar02() // encolar producto3
        {
            cola[0, 2].Enqueue(1);
            MessageBox.Show($" Dona: {cola[0, 2].Count}");
        }

        public void encolar03() // encolar producto4
        {
            cola[0, 3].Enqueue(1);
            MessageBox.Show($" Palomitas: {cola[0, 3].Count}");
        }

        public void encolar04() // encolar producto5
        {
            cola[0, 4].Enqueue(1);
            MessageBox.Show($" Yogurt: {cola[0, 4].Count}");
        }

        public void encolar05() // encolar producto6
        {

            cola[0, 5].Enqueue(1);
            MessageBox.Show($" Sandwich: {cola[0, 5].Count}");
        }

        public void encolar06() // encolar producto7
        {

            cola[0, 6].Enqueue(1);
            MessageBox.Show($" Dulce: {cola[0, 6].Count}");
        }

        public void encolar07() // encolar producto8
        {

            cola[0, 7].Enqueue(1);
            MessageBox.Show($" Pretzel: {cola[0, 7].Count}");
        }

        public void encolar08() // encolar producto9
        {
            cola[0, 8].Enqueue(1);
            MessageBox.Show($" Papas: {cola[0, 8].Count}");
        }

        public void encolar09() // encolar producto10
        {
            cola[0, 9].Enqueue(1);
            MessageBox.Show($" Macaroons: {cola[0, 9].Count}");
        }

        public void encolar010() // encolar producto11
        {
            cola[0, 10].Enqueue(1);
            MessageBox.Show($" Barrita Energetica: {cola[0, 10].Count}");
        }

        public void encolar011() // encolar producto12
        {
            cola[0, 11].Enqueue(1);
            MessageBox.Show($" Cupcake: {cola[0, 11].Count}");
        }

        public void encolar012() // encolar producto13
        {
            cola[0, 12].Enqueue(1);
            MessageBox.Show($" Paleta: {cola[0, 12].Count}");
        }

        public void encolar013() // encolar producto14
        {
            cola[0, 13].Enqueue(1);
            MessageBox.Show($" Pan: {cola[0, 13].Count}");
        }

        public void encolar014() // encolar producto15
        {
            cola[0, 14].Enqueue(1);
            MessageBox.Show($" Pancakes: {cola[0, 14].Count}");
        }

        public bool desencolarProducto(int indice)
        {
            if (indice < 0 && indice >= 15) 
            {
                if (cola[0, indice].Count > 0)
                {
                    cola[0, indice].Dequeue();
                    return true;
                }
                else
                {
                    MessageBox.Show("El producto seleccionado no está disponible.");
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Índice de producto inválido.");
                return false; // Índice inválido
            }
        }

        public int obtenerCantidadEnCola(int indice)
        {

            if (indice < 0 || indice >= 15 ) 
                return 0;


            return cola[0, indice].Count;
        }

    }

}


   

