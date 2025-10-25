using System;

namespace GestionInventarios
{
    class Program
    {
        static void Main(string[] args)
        {
            GestorInventario gestor = new GestorInventario();
            bool salir = false;
            
            while (!salir)
            {
                Console.Clear();
                
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║                                            ║");
                Console.WriteLine("║   SISTEMA DE GESTIÓN DE INVENTARIOS        ║");
                Console.WriteLine("║                                            ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("  1. 📦 Agregar Producto");
                Console.WriteLine("  2. 🔄 Actualizar Stock");
                Console.WriteLine("  3. 🔍 Buscar Producto por Nombre");
                Console.WriteLine("  4. 📋 Mostrar Inventario Completo");
                Console.WriteLine("  5. 🗑️  Eliminar Producto");
                Console.WriteLine("  6. 🚪 Salir");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════");
                Console.Write("Seleccione una opción (1-6): ");
                
                string opcion = Console.ReadLine();
                
                switch (opcion)
                {
                    case "1":
                        gestor.AgregarProducto();
                        break;
                        
                    case "2":
                        gestor.ActualizarStock();
                        break;
                        
                    case "3":
                        gestor.BuscarProductoPorNombre();
                        break;
                        
                    case "4":
                        gestor.MostrarInventarioCompleto();
                        break;
                        
                    case "5":
                        gestor.EliminarProducto();
                        break;
                        
                    case "6":
                        salir = true;
                        Console.Clear();
                        Console.WriteLine("\n╔════════════════════════════════════╗");
                        Console.WriteLine("║   ¡Gracias por usar el sistema!    ║");
                        Console.WriteLine("║          ¡Hasta pronto!            ║");
                        Console.WriteLine("╚════════════════════════════════════╝\n");
                        break;
                        
                    default:
                        Console.WriteLine("\n❌ Opción inválida. Por favor seleccione una opción entre 1 y 6.");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
            
            Console.WriteLine("Presione cualquier tecla para cerrar...");
            Console.ReadKey();
        }
    }
}
