namespace Biblioteca
{
    public class Producto
    {
        public int cod;
        public string producto;
        public int stock;
        public float precio;
        public int ventas;

        public Producto()
        {
            cod = 0;
            producto = "";
            stock = 0;
            precio = 0;
            ventas = 0;
        }
        public override string ToString()
        {
            return $"Codigo: {cod} - Producto: {producto} - Stock: {stock} - Precio: S/. {precio} - Ventas: {ventas}";
        }
    }
}