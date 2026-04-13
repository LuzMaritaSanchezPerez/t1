using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca;

namespace Tienda_Electrónica
{
   public class Program
    {
        static void Main(string[] args)
        {
            Inventario ld = new Inventario();

            Console.WriteLine("Bienvenido a la tienda electrónica");

            int op = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Mostrar inventario");
                Console.WriteLine("3. Buscar producto");
                Console.WriteLine("4. Eliminar producto");
                Console.WriteLine("5.  ");
                Console.WriteLine("6. Navegar ");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Chau");
                        break;
                    case 1:

                        //Producto n1 = new Producto();
                        //n1.producto = "Laptop";
                        //n1.precio = 2300;
                        //n1.stock = 10;
                        //n1.ventas = 0;

                        //Producto n2 = new Producto();
                        //n2.producto = "CPU";
                        //n2.precio = 8000;
                        //n2.stock = 5;
                        //n2.ventas = 0;

                        //ld.Agregar(n1);
                        //ld.Agregar(n2);

                        Producto p = new Producto();
                        Console.Write("Ingrese el nombre del producto: ");
                        p.producto = Console.ReadLine();
                        Console.Write("Ingrese el precio del producto: ");
                        p.precio = float.Parse(Console.ReadLine());
                        Console.Write("Ingrese el stock del producto: ");
                        p.stock = int.Parse(Console.ReadLine());
                        ld.Agregar(p);

                        break;
                    case 2:
                        ld.Mostrar();
                        break;
                    case 3:
                        //int p;
                        //Console.Write("Buscar un producto: ");
                        //p = int.Parse(Console.ReadLine());
                        //ld.Buscarbi(p);
                        break;
                    case 4:
                        int c;
                        Console.Write("Ingresa producto a eliminar: ");
                        c = int.Parse(Console.ReadLine());

                        ld.Eliminar(c);
                        break;
                    case 5:
                        
                        break;
                    case 6:

                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }

                Console.ReadKey();
            } while (op != 0);
        }
    }
    
}
