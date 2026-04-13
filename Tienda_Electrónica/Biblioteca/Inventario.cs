using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Inventario
    {
        public Nodo primero = null;
        public Nodo ultimo = null;
        public int longitud = 0;
        static public int cont = 1000;
        public void Agregar(Producto prod)
        {
            
            prod.cod = cont++;
            Nodo nuevo = new Nodo();
            nuevo.dato = prod;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.sig = nuevo;
                nuevo.ant = ultimo;
                ultimo = nuevo;
            }
        }
        public void Mostrar()
        {
           Nodo actual = primero;
           while (actual != null)
           {
               Console.WriteLine(actual.dato);
               actual = actual.sig;
           }
        }
        public bool Buscarbi(int seek)
        {
            Nodo actual = primero;

            while (actual != null)
            {
                if (actual.dato.cod == seek)
                {
                    Console.WriteLine("Elemento encontrado");
                    return true;
                }
                actual = actual.sig;
            }

            return false;
        }

        public int contar(int cont)
        {
            int contador = 0;
            Nodo actual = primero;

            while (actual != null)
            {
                contador++;
                actual = actual.sig;
            }

            return contador;
        }
        public void Eliminar(int code)
        {
            Nodo temp = primero;

            while (temp != null)
            {
                if (temp.dato.cod == code)
                {
                    //proceder a eliminar
                    if (temp == primero)
                    {
                        primero = temp.sig;
                        primero.ant = null;

                    }
                    else if (temp == ultimo)
                    {
                        ultimo = ultimo.ant;
                        ultimo.sig = null;
                    }
                    else
                    {
                        temp.ant.sig = temp.sig;
                        temp.ant.sig = temp.sig;
                    }
                    return;
                }
                temp = temp.sig;
            }
            Console.WriteLine("Elemento no eliminado");

        }
    }
}
