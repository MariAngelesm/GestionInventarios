using System;

namespace GestionInventarios
{
    public class Producto
    {
        // Propiedades
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int CantidadStock { get; set; }
        
        // Constructor
        public Producto(int id, string nombre, decimal precioUnitario, int cantidadStock)
        {
            Id = id;
            Nombre = nombre;
            PrecioUnitario = precioUnitario;
            CantidadStock = cantidadStock;
        }
        
        // Método para mostrar información
        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Precio: ${PrecioUnitario:N0} COP");
            Console.WriteLine($"Stock: {CantidadStock} unidades");
            Console.WriteLine("----------------------------------------");
        }
        
        // Método para calcular valor total
        public decimal CalcularValorTotal()
        {
            return PrecioUnitario * CantidadStock;
        }
    }
}