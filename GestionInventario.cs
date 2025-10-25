using System;
using System.Collections.Generic;

namespace GestionInventarios
{
    public class GestorInventario
    {
        private List<Producto> productos;
        private int contadorId;
        
        public GestorInventario()
        {
            productos = new List<Producto>();
            contadorId = 1;
        }
        
        // 1. AGREGAR PRODUCTO
        public void AgregarProducto()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║     AGREGAR NUEVO PRODUCTO         ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("\n❌ Error: El nombre no puede estar vacío.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Ingrese el precio unitario (COP): $");
            string precioTexto = Console.ReadLine();
            
            decimal precio;
            bool precioValido = decimal.TryParse(precioTexto, out precio);
            
            if (!precioValido || precio <= 0)
            {
                Console.WriteLine("\n❌ Error: El precio debe ser un número mayor que cero.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Ingrese la cantidad inicial: ");
            string cantidadTexto = Console.ReadLine();
            
            int cantidad;
            bool cantidadValida = int.TryParse(cantidadTexto, out cantidad);
            
            if (!cantidadValida || cantidad < 0)
            {
                Console.WriteLine("\n❌ Error: La cantidad debe ser un número mayor o igual a cero.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Producto nuevoProducto = new Producto(contadorId, nombre, precio, cantidad);
            productos.Add(nuevoProducto);
            contadorId++;
            
            Console.WriteLine("\n✅ ¡Producto agregado exitosamente!");
            Console.WriteLine($"ID asignado: {nuevoProducto.Id}");
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
        
        // 2. ACTUALIZAR STOCK
        public void ActualizarStock()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║       ACTUALIZAR STOCK             ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            
            if (productos.Count == 0)
            {
                Console.WriteLine("❌ No hay productos en el inventario.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine("Productos disponibles:\n");
            foreach (Producto p in productos)
            {
                Console.WriteLine($"[{p.Id}] {p.Nombre} - Stock actual: {p.CantidadStock}");
            }
            
            Console.Write("\nIngrese el ID del producto: ");
            string idTexto = Console.ReadLine();
            
            int id;
            bool idValido = int.TryParse(idTexto, out id);
            
            if (!idValido)
            {
                Console.WriteLine("\n❌ Error: ID inválido.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Producto producto = null;
            foreach (Producto p in productos)
            {
                if (p.Id == id)
                {
                    producto = p;
                    break;
                }
            }
            
            if (producto == null)
            {
                Console.WriteLine($"\n❌ Error: No existe un producto con ID {id}.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine($"\nProducto seleccionado: {producto.Nombre}");
            Console.WriteLine($"Stock actual: {producto.CantidadStock}");
            
            Console.WriteLine("\n¿Qué desea hacer?");
            Console.WriteLine("1. Aumentar stock");
            Console.WriteLine("2. Disminuir stock");
            Console.Write("\nOpción: ");
            string opcion = Console.ReadLine();
            
            Console.Write("Ingrese la cantidad: ");
            string cantidadTexto = Console.ReadLine();
            
            int cantidad;
            bool cantidadValida = int.TryParse(cantidadTexto, out cantidad);
            
            if (!cantidadValida || cantidad <= 0)
            {
                Console.WriteLine("\n❌ Error: La cantidad debe ser un número positivo.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            if (opcion == "1")
            {
                producto.CantidadStock += cantidad;
                Console.WriteLine($"\n✅ Stock actualizado. Nuevo stock: {producto.CantidadStock}");
            }
            else if (opcion == "2")
            {
                if (producto.CantidadStock < cantidad)
                {
                    Console.WriteLine($"\n❌ Error: No hay suficiente stock.");
                    Console.WriteLine($"Stock disponible: {producto.CantidadStock}");
                    Console.WriteLine($"Intentando quitar: {cantidad}");
                }
                else
                {
                    producto.CantidadStock -= cantidad;
                    Console.WriteLine($"\n✅ Stock actualizado. Nuevo stock: {producto.CantidadStock}");
                }
            }
            else
            {
                Console.WriteLine("\n❌ Opción inválida.");
            }
            
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
        
        // 3. BUSCAR PRODUCTO POR NOMBRE
        public void BuscarProductoPorNombre()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║       BUSCAR PRODUCTO              ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            
            if (productos.Count == 0)
            {
                Console.WriteLine("❌ No hay productos en el inventario.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Ingrese el nombre del producto: ");
            string nombreBuscar = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(nombreBuscar))
            {
                Console.WriteLine("\n❌ Error: Debe ingresar un nombre.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            List<Producto> productosEncontrados = new List<Producto>();
            
            foreach (Producto p in productos)
            {
                if (p.Nombre.ToLower().Contains(nombreBuscar.ToLower()))
                {
                    productosEncontrados.Add(p);
                }
            }
            
            if (productosEncontrados.Count == 0)
            {
                Console.WriteLine($"\n❌ No se encontraron productos con el nombre '{nombreBuscar}'.");
            }
            else
            {
                Console.WriteLine($"\n✅ Se encontraron {productosEncontrados.Count} producto(s):\n");
                
                foreach (Producto p in productosEncontrados)
                {
                    p.MostrarInformacion();
                }
            }
            
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
        
        // 4. MOSTRAR INVENTARIO COMPLETO
        public void MostrarInventarioCompleto()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║       INVENTARIO COMPLETO          ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            
            if (productos.Count == 0)
            {
                Console.WriteLine("❌ El inventario está vacío.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine($"Total de productos: {productos.Count}\n");
            
            foreach (Producto p in productos)
            {
                p.MostrarInformacion();
            }
            
            decimal valorTotal = 0;
            foreach (Producto p in productos)
            {
                valorTotal += p.CalcularValorTotal();
            }
            
            Console.WriteLine("════════════════════════════════════");
            Console.WriteLine($"💰 VALOR TOTAL DEL INVENTARIO: ${valorTotal:N0} COP");
            Console.WriteLine("════════════════════════════════════");
            
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
        
        // 5. ELIMINAR PRODUCTO
        public void EliminarProducto()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║       ELIMINAR PRODUCTO            ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            
            if (productos.Count == 0)
            {
                Console.WriteLine("❌ No hay productos en el inventario.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine("Productos disponibles:\n");
            foreach (Producto p in productos)
            {
                Console.WriteLine($"[{p.Id}] {p.Nombre}");
            }
            
            Console.Write("\nIngrese el ID del producto a eliminar: ");
            string idTexto = Console.ReadLine();
            
            int id;
            bool idValido = int.TryParse(idTexto, out id);
            
            if (!idValido)
            {
                Console.WriteLine("\n❌ Error: ID inválido.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Producto producto = null;
            foreach (Producto p in productos)
            {
                if (p.Id == id)
                {
                    producto = p;
                    break;
                }
            }
            
            if (producto == null)
            {
                Console.WriteLine($"\n❌ Error: No existe un producto con ID {id}.");
                Console.WriteLine("Presione cualquier tecla para volver al menú...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine($"\n⚠️  ¿Está seguro que desea eliminar '{producto.Nombre}'?");
            Console.Write("Escriba 'SI' para confirmar: ");
            string confirmacion = Console.ReadLine();
            
            if (confirmacion.ToUpper() == "SI")
            {
                productos.Remove(producto);
                Console.WriteLine("\n✅ Producto eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n❌ Eliminación cancelada.");
            }
            
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}