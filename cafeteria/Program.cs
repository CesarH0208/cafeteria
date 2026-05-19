using System;

namespace cafeteria
{
    class Bebida
    {
        private string nombre;
        private string tamano;
        private double costo;
        

        public Bebida(string nombre, string tamano, double costo)
        {
            this.nombre = nombre;
            this.tamano = tamano;
            this.costo = costo;
        }

        public void pedido()
        {
            Console.WriteLine("preparando un " + nombre + " tamaño " + tamano);
        }

        public void Descuento(double porcentaje)
        {
            if(porcentaje>0 && porcentaje<=100)
            {
                double descuento= costo*(porcentaje/100);
                costo = costo - descuento;

                Console.WriteLine(" $" + descuento + " aplicado a " + nombre);
            }
            else
            {
                Console.WriteLine("porcentaje no permitido");
            }
        }
        public void Mostrar()
        {
            Console.WriteLine("esto es un " + nombre + " de tamaño " + tamano + " con un costo de " + costo);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            string tamano;
            double costo;

            Console.WriteLine("Nombre de la bebida 1: ");
            nombre=Console.ReadLine();

            Console.WriteLine("Tamaño: ");
            tamano = Console.ReadLine();

            Console.WriteLine("Precio: ");
            costo=Convert.ToDouble(Console.ReadLine());

            Bebida bebida1=new Bebida(nombre, tamano, costo);

            Console.WriteLine("Nombre de la bebida 2: ");
            nombre = Console.ReadLine();

            Console.WriteLine("Tamaño: ");
            tamano = Console.ReadLine();

            Console.WriteLine("Precio: ");
            costo = Convert.ToDouble(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre, tamano, costo);

            Console.WriteLine("Nombre de la bebida 3: ");
            nombre = Console.ReadLine();

            Console.WriteLine("Tamaño: ");
            tamano = Console.ReadLine();

            Console.WriteLine("Precio: ");
            costo = Convert.ToDouble(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre, tamano, costo);


            bebida1.Descuento(10);

            Console.WriteLine("\n Preparando bebidas");
            bebida1.pedido();
            bebida2.pedido();
            bebida3.pedido();

            Console.WriteLine("\n Descripcion");
            bebida1.Mostrar();
            bebida2.Mostrar();
            bebida3.Mostrar();

            Console.ReadKey();

        }
    }
}
